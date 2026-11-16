using System;
using System.IO;
using System.Text;

namespace KR_DataHiding {
    // Извлечённые из контейнера данные.
    public class ExtractedPayload {
        public string FileName; // null для сообщения
        public byte[] Content;
    }

    // Структура скрываемого блока (см. таблицу в задании):
    //   GOOD (4) | padBits (1) | flag (1) |
    //   для сообщения: размер (8) | сообщение;
    //   для файла: размер имени (2) | имя | размер файла (8) | содержимое.
    // При наличии пароля весь блок целиком дополняется нулями до кратности
    // 64 битам и шифруется 'Магмой'.
    public class PayloadCodec {
        private const uint SignatureValue = 0x444F4F47; // "GOOD" в little-endian

        public static byte[] Build(byte[] content, string fileName, string password) {
            using (MemoryStream stream = new MemoryStream()) {
                byte[] signature = BitConverter.GetBytes(SignatureValue);
                stream.Write(signature, 0, signature.Length);
                stream.WriteByte(0); // padBits, заполняется ниже
                stream.WriteByte(fileName == null ? (byte)0 : (byte)1);

                byte[] contentSize = BitConverter.GetBytes((ulong)content.Length);

                if (fileName == null) {
                    stream.Write(contentSize, 0, contentSize.Length);
                } else {
                    byte[] name = Encoding.UTF8.GetBytes(fileName);
                    byte[] nameSize = BitConverter.GetBytes((ushort)name.Length);

                    stream.Write(nameSize, 0, nameSize.Length);
                    stream.Write(name, 0, name.Length);
                    stream.Write(contentSize, 0, contentSize.Length);
                }

                stream.Write(content, 0, content.Length);

                byte[] block = stream.ToArray();
                if (string.IsNullOrEmpty(password)) {
                    return block;
                }

                int padBytes = (8 - block.Length % 8) % 8;
                block[4] = (byte)(padBytes * 8);

                byte[] padded = new byte[block.Length + padBytes];
                Buffer.BlockCopy(block, 0, padded, 0, block.Length);

                return new Magma(password).Encrypt(padded);
            }
        }

        public static ExtractedPayload Extract(WavFile wav, string password) {
            bool encrypted = !string.IsNullOrEmpty(password);
            Magma magma = encrypted ? new Magma(password) : null;

            // В начале блока: GOOD (4), padBits (1), flag (1) и размер данных.
            byte[] block = ReadBytes(wav, magma, 14);

            uint signature = BitConverter.ToUInt32(block, 0);
            if (signature != SignatureValue) {
                throw new Exception(
                    encrypted
                    ? "Неверная парольная фраза или скрытая информация не найдена."
                    : "Скрытая информация не найдена."
                );
            }

            bool isFile = block[5] == 1;
            int nameLength = isFile ? BitConverter.ToUInt16(block, 6) : 0;
            int sizeOffset = isFile ? 8 + nameLength : 6;
            int contentOffset = sizeOffset + 8;

            if (contentOffset > block.Length) {
                block = ReadBytes(wav, magma, contentOffset);
            }

            string fileName = isFile ? Encoding.UTF8.GetString(block, 8, nameLength) : null;
            int contentLength = (int)BitConverter.ToUInt64(block, sizeOffset);
            int totalLength = contentOffset + contentLength;

            if (totalLength > block.Length) {
                block = ReadBytes(wav, magma, totalLength);
            }

            byte[] content = new byte[contentLength];
            Buffer.BlockCopy(block, contentOffset, content, 0, contentLength);

            return new ExtractedPayload {
                FileName = fileName,
                Content = content
            };
        }

        // Читает блок с начала секции данных; при наличии пароля расшифровывает его.
        private static byte[] ReadBytes(WavFile wav, Magma magma, int length) {
            if (magma == null) {
                return wav.Extract(length);
            }
            return magma.Decrypt(wav.Extract((length + 7) / 8 * 8));
        }
    }
}
