using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab1 {
    public class User {
        public string Name { get; set; }
        public bool PassNeedChange { get; set; }
        public bool Blocked { get; set; }
        public bool PassRestrictions { get; set; }

        [Browsable(false)] public byte[] PasswordCrypto;
        [Browsable(false)] public string Password {
            get {
                byte gamma = 1;
                const byte a = 5;
                const byte c = 3;

                string pass = "";

                for (int i = 0; i < PasswordCrypto.Length; i += 2) {
                    byte low = PasswordCrypto[i];
                    low = (byte)(low ^ gamma);
                    gamma = (byte)(a * gamma + c);

                    byte upp = PasswordCrypto[i + 1];
                    upp = (byte)(upp ^ gamma);
                    gamma = (byte)(a * gamma + c);

                    pass += (char)((upp << 8) + low);
                }
                return pass;
            } 
            
            set {
                byte gamma = 1;
                const byte a = 5;
                const byte c = 3;
                
                PasswordCrypto = new byte[2 * value.Length];

                for (int i = 0; i < value.Length; i++) {
                    byte low = (byte)value[i];
                    PasswordCrypto[2 * i] = (byte)(low ^ gamma);
                    gamma = (byte)(a * gamma + c);

                    byte upp = (byte)(value[i] >> 8);
                    PasswordCrypto[2 * i + 1] = (byte)(upp ^ gamma);
                    gamma = (byte)(a * gamma + c);
                }
            } 
        }

        public User(string name, string pass, bool block, bool passRestrict) {
            Name = name.Trim().ToLower();
            Password = pass;
            Blocked = block;
            PassRestrictions = passRestrict;
            PassNeedChange = pass.Equals("");
        }

        public User(byte[] name, byte[] pass, bool block, bool passRestrict) { 
            Name = Encoding.Unicode.GetString(name);
            PasswordCrypto = pass;
            Blocked = block;
            PassRestrictions = passRestrict;
            PassNeedChange = Password.Equals("");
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
            return IsPasswordCorrect(Password);
        }
    }

    public class DB {
        public const int MAX_LENGTH = 255 / 2;

        public string fileName;
        FileStream f;

        public bool isChanged;
        public List<User> users;

        public DB(string fileName = "data.bin") {
            this.fileName = fileName;
            isChanged = false;
            users = new List<User>();

            if (!File.Exists(fileName)) {
                f = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);
                
                User admin = new User("admin", "", false, true);
                AddUser(admin);
                
                SaveDB();
            } else {
                f = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite);
                LoadDB();
            }
        }

        public const int USER_CORRECT = 100;
        public const int USER_NAME_LENGTH = -100;
        public const int USER_PASS_LENGTH = -101;
        public const int USER_PASS_RESTRICT = -102;
        public int IsUserCorrect(User user) {
            if (user.Name.Length > MAX_LENGTH || user.Name.Length == 0) return USER_NAME_LENGTH;
            if (user.Password.Length > MAX_LENGTH)                      return USER_PASS_LENGTH;
            if (!user.IsPasswordCorrect())                              return USER_PASS_RESTRICT;
            return USER_CORRECT;
        }

        public const int USER_SAVE = 200;
        public const int USER_NAME_UNIQUE = -200;
        public int AddUser(User user) {
            if (users.Count == Int32.MaxValue) {
                CriticalError("Достигнуто максимальное количество пользователей!");
            }

            int checkUser = IsUserCorrect(user);
            if (checkUser != USER_CORRECT) {
                return checkUser;
            }

            if (FindUser(user) != FIND_NAME_INVALID) {
                return USER_NAME_UNIQUE;
            }

            users.Add(user);
            isChanged = true;

            return USER_SAVE;
        }

        public int UpdateUserPassword(int userID, string oldPass, string newPass) {
            if (userID < 0 || userID >= users.Count)                       return FIND_NAME_INVALID;

            User user = users[userID];
            if (!user.Password.Equals(oldPass))                            return FIND_PASS_INVALID;
            if (user.PassRestrictions && !User.IsPasswordCorrect(newPass)) return USER_PASS_RESTRICT;
            if (newPass.Length > MAX_LENGTH || newPass.Length == 0)        return USER_PASS_LENGTH;

            user.Password = newPass;
            user.PassNeedChange = false;
            isChanged = true;

            return USER_SAVE;
        }

        public void SaveDB() {
            if (!File.Exists(fileName)) {
                CriticalError("Файл данных был удален!");
            }

            f.Seek(0, SeekOrigin.Begin);
            f.Write(BitConverter.GetBytes(users.Count), 0, 4);

            Encoding u = Encoding.Unicode;

            foreach (User user in users) {
                if (user.PassNeedChange) {
                    user.Password = "";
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
                    CriticalError();
                }

                size = f.ReadByte();
                byte[] pass = new byte[size];
                if (f.Read(pass, 0, size) != size) {
                    CriticalError();
                }

                int userParams = f.ReadByte();
                bool block = (userParams & (1 << 1)) > 0;
                bool restrict = (userParams & (1 << 0)) > 0;

                users.Add(new User(name, pass, block, restrict));
            }
            isChanged = false;
        }

        public const int FIND_ADMIN = 10;
        public const int FIND_USER = 11;
        public const int FIND_NAME_INVALID = -10;
        public const int FIND_PASS_INVALID = -11;
        public int FindUser(User userRequest, out int userID) {
            for (userID = 0; userID < users.Count; userID++) {
                User user = users[userID];

                if (user.Name.Equals(userRequest.Name)) {
                    if (user.Password.Equals(userRequest.Password)) {
                        return user.Name == "admin" ? FIND_ADMIN : FIND_USER;
                    } else {
                        return FIND_PASS_INVALID;
                    }
                }
            }
            userID = -1;
            return FIND_NAME_INVALID;
        }

        public int FindUser(User userRequest) {
            return FindUser(userRequest, out _);
        }

        private void CriticalError(string message = "Файл данных был поврежден!") {
            f.Close();
            MessageBox.Show(message, "Критическая ошибка");
            Environment.Exit(0);
        }
    }
}
