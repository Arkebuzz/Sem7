using System;
using System.Linq;
using System.Text;

namespace KR_DataHiding {
    // Извлечённые из контейнера данные.
    public class ExtractedPayload {
        public string FileName;  // null для сообщения
        public byte[] Content;
    }

    // Структура скрываемого блока:
    //   HIDDEN (6) | flag (1) | padBits (1) |
    //   для сообщения: размер (4) | сообщение;
    //   для файла: размер имени (4) | размер файла (4) | имя | содержимое.
    // При наличии пароля весь блок шифруется 'Магмой'.
    public class PayloadCodec {
        private static readonly byte[] signature = { 0x47, 0x48, 0x49, 0x44, 0x45, 0x4E };  // HIDDEN

        public static byte[] Build(byte[] content, string fileName, string password) {
            byte[] result;
            byte padBits;

            if (string.IsNullOrEmpty(fileName)) {
                // Скрываем сообщение
                int size = signature.Length + 1 + 1 + 4 + content.Length;
                padBits = (byte)((8 - (size % 8)) % 8);
                size += padBits;

                result = new byte[size];

                int cur_pos = signature.Length;
                Array.Copy(signature, 0, result, 0, signature.Length);
                result[cur_pos++] = 0x00;
                result[cur_pos++] = padBits;
                Array.Copy(BitConverter.GetBytes(content.Length), 0, result, cur_pos, 4);
                cur_pos += 4;
                Array.Copy(content, 0, result, cur_pos, content.Length);
            } else {
                // Скрываем файл
                byte[] name = Encoding.UTF8.GetBytes(fileName);

                int size = signature.Length + 1 + 1 + 4 + name.Length + 4 + content.Length;
                padBits = (byte)((8 - (size % 8)) % 8);
                size += padBits;

                result = new byte[size];

                int cur_pos = signature.Length;
                Array.Copy(signature, 0, result, 0, signature.Length);
                result[cur_pos++] = 0xFF;
                result[cur_pos++] = padBits;
                Array.Copy(BitConverter.GetBytes(name.Length), 0, result, cur_pos, 4);
                cur_pos += 4;
                Array.Copy(BitConverter.GetBytes(content.Length), 0, result, cur_pos, 4);
                cur_pos += 4;
                Array.Copy(name, 0, result, cur_pos, name.Length);
                cur_pos += name.Length;
                Array.Copy(content, 0, result, cur_pos, content.Length);
            }

            if (string.IsNullOrEmpty(password))
                return result;
            return new Magma(password).Encrypt(result);
        }

        public static ExtractedPayload Extract(WavFile wav, string password) {
            bool isCrypto = !string.IsNullOrEmpty(password);
            Magma magma = isCrypto ? new Magma(password) : null;

            bool isFile;
            byte padBits;
            int contentSize;
            int nameSize;

            byte[] data;
            byte[] sign = new byte[signature.Length];

            if (isCrypto) {
                int size = signature.Length + 10;
                size += (8 - size % 8) % 8;
                data = magma.Decrypt(wav.Extract(size));
                Array.Copy(data, sign, signature.Length);
            } else {
                int size = signature.Length + 10;
                data = wav.Extract(size);
                Array.Copy(data, sign, signature.Length);
            }

            if (!signature.SequenceEqual(sign)) {
                throw new Exception("Неверная парольная фраза или скрытая информация не найдена.");
            }

            if (data[signature.Length] == 0x00) {
                isFile = false;
                padBits = data[signature.Length + 1];
                nameSize = 0;
                contentSize = BitConverter.ToInt32(data, signature.Length + 2);
            } else if (data[signature.Length] == 0xFF) {
                isFile = true;
                padBits = data[signature.Length + 1];
                nameSize = BitConverter.ToInt32(data, signature.Length + 2);
                contentSize = BitConverter.ToInt32(data, signature.Length + 6);
            } else {
                throw new Exception("Данные повреждены!");
            }

            int metaSize = isFile ? 10 : 6;
            if ((signature.Length + metaSize + padBits + nameSize + contentSize) % 8 != 0) {
                throw new Exception("Данные повреждены!");
            }

            data = wav.Extract(signature.Length + metaSize + padBits + nameSize + contentSize);
            if (isCrypto) {
                data = magma.Decrypt(data);
            }

            int offset = signature.Length + metaSize;
            string fileName = null;
            byte[] content = new byte[contentSize];
            if (isFile) {
                fileName = Encoding.UTF8.GetString(data, offset, nameSize);
                offset += nameSize;
            }
            Array.Copy(data, offset, content, 0, contentSize);

            return new ExtractedPayload {
                FileName = fileName,
                Content = content
            };
        }
    }
}
