using System;
using System.IO;
using System.Text;

namespace KR_DataHiding {
    // WAV-файл: один бит скрытой информации в младшем байте каждой выборки PCM.
    public class WavFile {
        private byte[] bytes;
        private int dataOffset;
        private int dataLength;
        private int bytesPerSample;

        public long CapacityBytes;

        private WavFile(byte[] bytes, int dataOffset, int dataLength, int bytesPerSample) {
            this.bytes = bytes;
            this.dataOffset = dataOffset;
            this.dataLength = dataLength;
            this.bytesPerSample = bytesPerSample;
            CapacityBytes = dataLength / bytesPerSample / 8;
        }

        public static WavFile Load(string path) {
            byte[] bytes = File.ReadAllBytes(path);

            if (bytes.Length < 12
                || Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                || Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE") {
                throw new Exception("Выбранный файл не является WAV-файлом (формат RIFF/WAVE).");
            }

            bool formatFound = false;
            bool dataFound = false;
            bool pcm = false;
            int bitsPerSample = 0;
            int dataOffset = 0;
            int dataLength = 0;

            long position = 12;
            while (position + 8 <= bytes.Length) {
                string chunkId = Encoding.ASCII.GetString(bytes, (int)position, 4);
                long chunkSize = BitConverter.ToUInt32(bytes, (int)position + 4);
                long chunkDataOffset = position + 8;
                long available = bytes.Length - chunkDataOffset;

                // Некоторые файлы содержат заведомо большой размер секции.
                if (chunkSize > available) {
                    chunkSize = available;
                }

                if (chunkId == "fmt " && chunkSize >= 16) {
                    int audioFormat = BitConverter.ToUInt16(bytes, (int)chunkDataOffset);
                    bitsPerSample = BitConverter.ToUInt16(bytes, (int)chunkDataOffset + 14);

                    // WAVE_FORMAT_EXTENSIBLE: подформат PCM задан GUID начиная со смещения +24.
                    if (audioFormat == 1) {
                        pcm = true;
                    } else if (audioFormat == 0xFFFE && chunkSize >= 40) {
                        pcm = BitConverter.ToUInt16(bytes, (int)chunkDataOffset + 24) == 1;
                    }
                    formatFound = true;
                } else if (chunkId == "data") {
                    dataOffset = (int)chunkDataOffset;
                    dataLength = (int)chunkSize;
                    dataFound = true;
                }

                long next = chunkDataOffset + chunkSize + (chunkSize & 1);
                if (next <= position) {
                    break;
                }
                position = next;
            }

            if (!formatFound || !dataFound) {
                throw new Exception("В WAV-файле отсутствует секция формата (fmt) или данных (data).");
            }
            if (dataLength <= 0) {
                throw new Exception("Секция данных WAV-файла пуста.");
            }
            if (!pcm) {
                throw new Exception("Поддерживаются только WAV-файлы без сжатия (PCM).");
            }
            if (bitsPerSample != 8 && bitsPerSample != 16 && bitsPerSample != 24 && bitsPerSample != 32) {
                throw new Exception("Поддерживаются WAV-файлы с разрядностью 8, 16, 24 или 32 бита.");
            }

            return new WavFile(bytes, dataOffset, dataLength, bitsPerSample / 8);
        }

        // Записывает байты в младшие биты первых байтов выборок.
        public void Insert(byte[] data) {
            if (data.Length > CapacityBytes) {
                throw new Exception($"Недостаточно места в контейнере: требуется {data.Length} байт, доступно {CapacityBytes} байт.");
            }

            long bitIndex = 0;
            for (int i = 0; i < data.Length; i++) {
                for (int bit = 7; bit >= 0; bit--) {
                    int index = dataOffset + (int)(bitIndex * bytesPerSample);
                    bytes[index] = (byte)((bytes[index] & 0xFE) | ((data[i] >> bit) & 1));
                    bitIndex++;
                }
            }
        }

        // Читает байты с начала секции данных.
        public byte[] Extract(long byteCount) {
            if (byteCount < 0 || byteCount > CapacityBytes) {
                throw new Exception("В контейнере недостаточно данных.");
            }

            byte[] result = new byte[(int)byteCount];
            long bitIndex = 0;

            for (int i = 0; i < result.Length; i++) {
                int value = 0;
                for (int bit = 0; bit < 8; bit++) {
                    int index = dataOffset + (int)(bitIndex * bytesPerSample);
                    value = (value << 1) | (bytes[index] & 1);
                    bitIndex++;
                }
                result[i] = (byte)value;
            }
            return result;
        }

        public void Save(string path) {
            File.WriteAllBytes(path, bytes);
        }
    }
}
