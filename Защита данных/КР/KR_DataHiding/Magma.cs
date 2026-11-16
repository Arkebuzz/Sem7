using System;
using System.Security.Cryptography;
using System.Text;

namespace KR_DataHiding {
    // Блочный шифр 'Магма' (ГОСТ Р 34.12-2015): блок 64 бита, ключ 256 бит.
    public class Magma {
        private const int BlockSize = 8;

        private static byte[][] SBox = {
            new byte[] { 12, 4, 6, 2, 10, 5, 11, 9, 14, 8, 13, 7, 0, 3, 15, 1 },
            new byte[] { 6, 8, 2, 3, 9, 10, 5, 12, 1, 14, 4, 7, 11, 13, 0, 15 },
            new byte[] { 11, 3, 5, 8, 2, 15, 10, 13, 14, 1, 7, 4, 12, 9, 6, 0 },
            new byte[] { 12, 8, 2, 1, 13, 4, 15, 6, 7, 0, 10, 5, 3, 14, 9, 11 },
            new byte[] { 7, 15, 5, 10, 8, 1, 6, 13, 0, 9, 3, 14, 11, 4, 2, 12 },
            new byte[] { 5, 13, 15, 6, 9, 2, 12, 10, 11, 7, 8, 1, 4, 3, 14, 0 },
            new byte[] { 8, 14, 2, 5, 6, 9, 1, 12, 15, 4, 11, 0, 13, 10, 3, 7 },
            new byte[] { 1, 7, 14, 13, 0, 5, 8, 3, 4, 15, 10, 6, 9, 12, 11, 2 }
        };

        private uint[] encryptKeys = new uint[32];

        public Magma(string password) {
            byte[] key;
            using (SHA256 sha256 = SHA256.Create()) {
                key = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            }

            uint[] keyWords = new uint[8];
            for (int i = 0; i < 8; i++) {
                keyWords[i] = ReadUInt32BE(key, i * 4);
            }

            // Раундовые ключи: K1..K8 три раза, затем K8..K1.
            for (int i = 0; i < 24; i++) {
                encryptKeys[i] = keyWords[i % 8];
            }
            for (int i = 0; i < 8; i++) {
                encryptKeys[24 + i] = keyWords[7 - i];
            }
        }

        public byte[] Encrypt(byte[] data) {
            return Process(data, false);
        }

        public byte[] Decrypt(byte[] data) {
            return Process(data, true);
        }

        private byte[] Process(byte[] data, bool decrypt) {
            if (data == null || data.Length % BlockSize != 0) {
                throw new Exception("Длина данных для 'Магмы' должна быть кратна 8 байтам.");
            }

            byte[] result = new byte[data.Length];
            for (int offset = 0; offset < data.Length; offset += BlockSize) {
                uint a1 = ReadUInt32BE(data, offset);
                uint a0 = ReadUInt32BE(data, offset + 4);

                for (int round = 0; round < 32; round++) {
                    uint roundKey = encryptKeys[decrypt ? 31 - round : round];
                    uint next = G(roundKey, a0) ^ a1;
                    a1 = a0;
                    a0 = next;
                }

                // Последнее преобразование G* не переставляет половины.
                WriteUInt32BE(result, offset, a0);
                WriteUInt32BE(result, offset + 4, a1);
            }
            return result;
        }

        private static uint G(uint key, uint value) {
            uint sum = unchecked(value + key);
            uint substituted = 0;

            for (int i = 0; i < 8; i++) {
                int nibble = (int)((sum >> (4 * i)) & 0xF);
                substituted |= (uint)SBox[i][nibble] << (4 * i);
            }

            return (substituted << 11) | (substituted >> 21);
        }

        private static uint ReadUInt32BE(byte[] data, int offset) {
            return ((uint)data[offset] << 24)
                 | ((uint)data[offset + 1] << 16)
                 | ((uint)data[offset + 2] << 8)
                 | data[offset + 3];
        }

        private static void WriteUInt32BE(byte[] data, int offset, uint value) {
            data[offset] = (byte)(value >> 24);
            data[offset + 1] = (byte)(value >> 16);
            data[offset + 2] = (byte)(value >> 8);
            data[offset + 3] = (byte)value;
        }
    }
}
