using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab1 {
    public class CryptoGamma {
        private readonly byte a;
        private readonly byte c;
        private readonly byte g0;

        public CryptoGamma(byte a = 5, byte c = 3, byte g0 = 1) {
            this.a = a;
            this.c = c;
            this.g0 = g0;
        }

        public string Decrypto(byte[] crypto) {
            byte gamma = g0;
            string text = "";

            for (int i = 0; i < crypto.Length; i += 2) {
                byte low = crypto[i];
                low = (byte)(low ^ gamma);
                gamma = (byte)(a * gamma + c);

                byte upp = crypto[i + 1];
                upp = (byte)(upp ^ gamma);
                gamma = (byte)(a * gamma + c);

                text += (char)((upp << 8) + low);
            }
            return text;
        }

        public byte[] Encrypto(string text) {
            byte gamma = g0;
            byte[] crypto = new byte[2 * text.Length];

            for (int i = 0; i < text.Length; i++) {
                byte low = (byte)text[i];
                crypto[2 * i] = (byte)(low ^ gamma);
                gamma = (byte)(a * gamma + c);

                byte upp = (byte)(text[i] >> 8);
                crypto[2 * i + 1] = (byte)(upp ^ gamma);
                gamma = (byte)(a * gamma + c);
            }
            return crypto;
        }
    }

    public class User {
        private CryptoGamma crpt = new CryptoGamma();

        public string Name { get; set; }
        public bool PassNeedChange { get; set; }
        public bool Blocked { get; set; }
        public bool PassRestrictions { get; set; }
        [Browsable(false)] public byte[] PasswordCrypto;

        public User(string name, string pass, bool block, bool passRestrict) {
            Name = name.Trim().ToLower();
            PasswordCrypto = crpt.Encrypto(pass);
            Blocked = block;
            PassRestrictions = passRestrict;
            PassNeedChange = pass == "";
        }

        public User(byte[] name, byte[] pass, bool block, bool passRestrict) { 
            Name = Encoding.Unicode.GetString(name);
            PasswordCrypto = pass;
            Blocked = block;
            PassRestrictions = passRestrict;
            PassNeedChange = IsPasswordEmpty();
        }

        public bool IsPasswordEmpty() {
            return PasswordCrypto.Length == 0;
        }

        public static bool IsPasswordCorrect(string password) {
            bool ruSymb = false;
            bool enSymb = false;

            foreach (char s in password) {
                if ('a' <= s && s <= 'z' || 'A' <= s && s <= 'Z')
                    enSymb = true;

                if ('а' <= s && s <= 'я' || 'А' <= s && s <= 'Я' || s == 'ё' || s == 'Ё')
                    ruSymb = true;

                if (enSymb && ruSymb)
                    break;
            }
            return enSymb && ruSymb;
        }

        public bool IsPasswordCorrect() {
            if (!PassRestrictions || PassNeedChange) return true;
            return IsPasswordCorrect(crpt.Decrypto(PasswordCrypto));
        }
    }

    public class DB {
        public const int MAX_LENGTH = 255 / 2;

        protected CryptoGamma crpt = new CryptoGamma();

        protected MemoryStream f;
        public bool isChanged;
        public List<User> users;

        public DB(MemoryStream memory = null) {
            isChanged = false;
            users = new List<User>();

            if (memory == null) {
                f = new MemoryStream();
                AddUser("admin", "", false, true);
                SaveDB();
            } else {
                f = memory;
                LoadDB();
            }
        }

        public void Dispose() {
            f.Close();
            users.Clear();
        }

        public const int USER_NAME_LENGTH = -100;
        public const int USER_NAME_UNIQUE = -101;
        public const int USER_PASS_LENGTH = -102;
        public const int USER_PASS_RESTRICT = -103;
        public const int USER_SAVE = 200;
        public int AddUser(string name, string pass, bool block, bool restr) {
            if (users.Count == Int32.MaxValue) {
                MessageBox.Show("Достигнуто максимальное количество пользователей!", "Критическая ошибка");
                return -1;
            }

            if (name.Length > MAX_LENGTH || name.Length == 0)               return USER_NAME_LENGTH;
            if (pass.Length > MAX_LENGTH)                                   return USER_PASS_LENGTH;
            if (pass.Length > 0 && restr && !User.IsPasswordCorrect(pass))  return USER_PASS_RESTRICT;

            if (FindUser(name, pass) != FIND_NAME_INVALID) {
                return USER_NAME_UNIQUE;
            }

            users.Add(new User(name, pass, block, restr));
            isChanged = true;

            return USER_SAVE;
        }

        public int UpdateUserPassword(int userID, string oldPass, string newPass) {
            if (userID < 0 || userID >= users.Count)                       return FIND_NAME_INVALID;

            User user = users[userID];
            if (crpt.Decrypto(user.PasswordCrypto) != oldPass)             return FIND_PASS_INVALID;
            if (user.PassRestrictions && !User.IsPasswordCorrect(newPass)) return USER_PASS_RESTRICT;
            if (newPass.Length > MAX_LENGTH || newPass.Length == 0)        return USER_PASS_LENGTH;

            user.PasswordCrypto = crpt.Encrypto(newPass);
            user.PassNeedChange = false;
            isChanged = true;

            return USER_SAVE;
        }

        public void SaveDB() {
            f.Seek(0, SeekOrigin.Begin);
            f.Write(BitConverter.GetBytes(users.Count), 0, 4);

            Encoding u = Encoding.Unicode;

            foreach (User user in users) {
                if (user.PassNeedChange) {
                    user.PasswordCrypto = new byte[0];
                }
                byte[] name = u.GetBytes(user.Name);
                byte[] pass = user.PasswordCrypto;
                f.Write(BitConverter.GetBytes(name.Length), 0, 1);
                f.Write(name, 0, name.Length);
                f.Write(BitConverter.GetBytes(pass.Length), 0, 1);
                f.Write(pass, 0, pass.Length);
                byte userParams = (byte)(
                    (user.Blocked ? 1 << 1 : 0) |
                    (user.PassRestrictions ? 1 : 0)
                );
                f.WriteByte(userParams);
            }
            f.SetLength(f.Position);
            f.Flush();

            isChanged = false;
        }

        public void LoadDB() {
            byte[] data = new byte[4];
            f.Seek(0, SeekOrigin.Begin);
            f.Read(data, 0, 4);
            int numUsers = BitConverter.ToInt32(data, 0);

            users.Clear();

            for (int i = 0; i < numUsers; i++) {
                int size = f.ReadByte();
                byte[] name = new byte[size];
                if (f.Read(name, 0, size) != size) {
                    throw new ArgumentException("Ошибка разбора файла!");
                }

                size = f.ReadByte();
                byte[] pass = new byte[size];
                if (f.Read(pass, 0, size) != size) {
                    throw new ArgumentException("Ошибка разбора файла!");
                }

                int userParams = f.ReadByte();
                bool block = (userParams & (1 << 1)) > 0;
                bool restrict = (userParams & (1 << 0)) > 0;

                users.Add(new User(name, pass, block, restrict));
            }

            if (FindUser("admin", null) != FIND_PASS_INVALID) {
                throw new ArgumentException("Ошибка разбора файла!");
            }

            isChanged = false;
        }

        public const int FIND_ADMIN = 10;
        public const int FIND_USER = 11;
        public const int FIND_NAME_INVALID = -10;
        public const int FIND_PASS_INVALID = -11;
        public int FindUser(string name, string pass, out int userID) {
            for (userID = 0; userID < users.Count; userID++) {
                User user = users[userID];

                if (user.Name == name) {
                    if (crpt.Decrypto(user.PasswordCrypto) == pass) {
                        return user.Name == "admin" ? FIND_ADMIN : FIND_USER;
                    } else {
                        return FIND_PASS_INVALID;
                    }
                }
            }
            userID = -1;
            return FIND_NAME_INVALID;
        }

        public int FindUser(string name, string pass) {
            return FindUser(name, pass, out _);
        }
    }

    public class CryptoDB : DB {
        public DB db;
        string fileName;
        byte[] hash;

        public CryptoDB(string fileName, byte[] hash) : base(DecryptoFile(fileName, hash)) {
            this.fileName = fileName;
            this.hash = hash;
        }

        public static byte[] GetHash(string text) {
            MD2Digest md2 = new MD2Digest();

            byte[] bytePass = Encoding.Unicode.GetBytes(text);
            md2.BlockUpdate(bytePass, 0, bytePass.Length);

            byte[] hash = new byte[md2.GetDigestSize()];
            md2.DoFinal(hash, 0);

            return hash;
        }

        private static MemoryStream DecryptoFile(string fileName, byte[] hash) {
            if (!File.Exists(fileName)) {
                return null;
            }

            RC4Engine rc4 = new RC4Engine();
            rc4.Init(false, new KeyParameter(hash));

            byte[] crypto = File.ReadAllBytes(fileName);
            byte[] data = new byte[crypto.Length];

            rc4.ProcessBytes(crypto, 0, crypto.Length, data, 0);

            MemoryStream memory = new MemoryStream();
            memory.Write(data, 0, data.Length);
            return memory;
        }

        public void WriteDB() {
            byte[] data = f.ToArray();
            byte[] crypto = new byte[data.Length];

            RC4Engine rc4 = new RC4Engine();
            rc4.Init(true, new KeyParameter(hash));
            rc4.ProcessBytes(data, 0, data.Length, crypto, 0);

            File.WriteAllBytes(fileName, crypto);
        }
    }
}
