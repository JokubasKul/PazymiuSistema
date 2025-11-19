using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace PazymiuSistema
{    
    static class Db
    {
        private static readonly string server = "localhost";
        private static readonly string database = "pazymiu_sistema";
        private static readonly string username = "root";
        private static readonly string password = "";
        private static readonly string conString = $"SERVER={server};DATABASE={database};UID={username};PASSWORD={password};";

        public static MySqlConnection GetConnection() => new MySqlConnection(conString);

        public static List<T> QueryList<T>(string sql, Action<MySqlCommand> parameterize, Func<MySqlDataReader, T> mapper)
        {
            var result = new List<T>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    parameterize?.Invoke(cmd);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            result.Add(mapper(r));
                        }
                    }
                }
            }
            return result;
        }

        public static T QuerySingle<T>(string sql, Action<MySqlCommand> parameterize, Func<MySqlDataReader, T> mapper)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    parameterize?.Invoke(cmd);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return mapper(r);
                        }
                    }
                }
            }
            return default;
        }

        public static int ExecuteNonQuery(string sql, Action<MySqlCommand> parameterize)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    parameterize?.Invoke(cmd);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string sql, Action<MySqlCommand> parameterize)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    parameterize?.Invoke(cmd);
                    return cmd.ExecuteScalar();
                }
            }
        }
            

        public static Naudotojas GautiNaudotojaPagalPilnaVarda(string pilnasVardas)
        {
            const string sql = "SELECT naudotojai_id, vardas, pavarde, role FROM naudotojusarasas WHERE CONCAT(vardas,' ',pavarde) = @fullname LIMIT 1;";
            return QuerySingle(sql, cmd => cmd.Parameters.AddWithValue("@fullname", pilnasVardas),
                r => new Naudotojas
                {
                    Id = r["naudotojai_id"].ToString(),
                    Vardas = r["vardas"].ToString(),
                    Pavarde = r["pavarde"].ToString(),
                    Role = r["role"].ToString()
                });
        }

        public static Studentas GautiStudentaPagalNaudotojoId(string naudotojoId)
        {
            const string sql = "SELECT studentai_id, naudotojai_id, grupe FROM studentusarasas WHERE naudotojai_id = @uid LIMIT 1;";
            return QuerySingle(sql, cmd => cmd.Parameters.AddWithValue("@uid", naudotojoId),
                r => new Studentas
                {
                    StudentasId = r["studentai_id"].ToString(),
                    NaudotojasId = r["naudotojai_id"].ToString(),
                    Grupe = r["grupe"].ToString()
                });
        }

        public static List<string> GautiDestytojoGrupes(string naudotojoId)
        {
            const string sql = "SELECT DISTINCT priklausancios_grupes FROM priklausanciugrupiusarasas WHERE naudotojai_id = @uid;";
            return QueryList(sql, cmd => cmd.Parameters.AddWithValue("@uid", naudotojoId), r => r["priklausancios_grupes"].ToString());
        }

        public static List<Dalykas> GautiDalykusGrupeiIrDestytojui(string grupe, string destytojoNaudotojoId)
        {
            const string sql = "SELECT dalykai_id, naudotojai_id, grupes_pavadinimas, dalykas FROM grupiudalykai WHERE grupes_pavadinimas = @g AND naudotojai_id = @uid;";
            return QueryList(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@g", grupe);
                cmd.Parameters.AddWithValue("@uid", destytojoNaudotojoId);
            }, r => new Dalykas
            {
                DalykasId = r["dalykai_id"].ToString(),
                NaudotojasId = r["naudotojai_id"].ToString(),
                Grupe = r["grupes_pavadinimas"].ToString(),
                Pavadinimas = r["dalykas"].ToString()
            });
        }

        public static List<Dalykas> GautiDalykusGrupei(string grupe)
        {
            const string sql = "SELECT dalykai_id, naudotojai_id, grupes_pavadinimas, dalykas FROM grupiudalykai WHERE grupes_pavadinimas = @g;";
            return QueryList(sql, cmd => cmd.Parameters.AddWithValue("@g", grupe),
                r => new Dalykas
                {
                    DalykasId = r["dalykai_id"].ToString(),
                    NaudotojasId = r["naudotojai_id"].ToString(),
                    Grupe = r["grupes_pavadinimas"].ToString(),
                    Pavadinimas = r["dalykas"].ToString()
                });
        }

        
        public static List<StudentListItem> GautiStudentusGrupeje(string grupe)
        {
            const string sql = @"
                SELECT s.studentai_id, n.vardas, n.pavarde
                FROM studentusarasas s
                JOIN naudotojusarasas n ON s.naudotojai_id = n.naudotojai_id
                WHERE s.grupe = @g;";
            return QueryList(sql, cmd => cmd.Parameters.AddWithValue("@g", grupe),
                r => new StudentListItem
                {
                    StudentasId = r["studentai_id"].ToString(),
                    Vardas = r["vardas"].ToString(),
                    Pavarde = r["pavarde"].ToString()
                });
        }

        public static List<Pazymys> GautiPazymius(string studentasId, string dalykasId)
        {
            const string sql = "SELECT pazymiai_id, studentai_id, dalykai_id, aprasymas, pazymys FROM pazymiusarasas WHERE studentai_id = @sid AND dalykai_id = @did;";
            return QueryList(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@sid", studentasId);
                cmd.Parameters.AddWithValue("@did", dalykasId);
            }, r => new Pazymys
            {
                PazymysId = r["pazymiai_id"].ToString(),
                StudentasId = r["studentai_id"].ToString(),
                DalykasId = r["dalykai_id"].ToString(),
                Aprasymas = r["aprasymas"].ToString(),
                Reiksme = Convert.ToInt32(r["pazymys"])
            });
        }

        public static string PridetiPazymi(string studentasId, string dalykasId, string aprasymas, int pazymys)
        {
            const string sql = "INSERT INTO pazymiusarasas (studentai_id, dalykai_id, aprasymas, pazymys) VALUES (@sid, @did, @a, @p); SELECT LAST_INSERT_ID();";
            return ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@sid", studentasId);
                cmd.Parameters.AddWithValue("@did", dalykasId);
                cmd.Parameters.AddWithValue("@a", aprasymas);
                cmd.Parameters.AddWithValue("@p", pazymys);
            })?.ToString();
        }

        public static int AtnaujintiPazymi(string pazymysId, int naujaReiksme)
        {
            const string sql = "UPDATE pazymiusarasas SET pazymys = @p WHERE pazymiai_id = @id;";
            return ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@p", naujaReiksme);
                cmd.Parameters.AddWithValue("@id", pazymysId);
            });
        }

        public static int PasalintiPazymi(string pazymysId)
        {
            const string sql = "DELETE FROM pazymiusarasas WHERE pazymiai_id = @id;";
            return ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@id", pazymysId));
        }

        
        public static void SukurtiGrupe(string grupe)
        {
            const string sql = "INSERT INTO priklausanciugrupiusarasas (naudotojai_id, priklausancios_grupes) VALUES (NULL, @g);";
            ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@g", grupe));
        }

        public static string PridetiNaudotoja(string vardas, string pavarde, string role)
        {
            const string sql = "INSERT INTO naudotojusarasas (vardas, pavarde, role) VALUES (@v, @p, @r); SELECT LAST_INSERT_ID();";
            return ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@v", vardas);
                cmd.Parameters.AddWithValue("@p", pavarde);
                cmd.Parameters.AddWithValue("@r", role);
            })?.ToString();
        }

        public static string PridetiStudenta(string naudotojoId, string grupe)
        {
            const string sql = "INSERT INTO studentusarasas (naudotojai_id, grupe) VALUES (@uid, @g); SELECT LAST_INSERT_ID();";
            return ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@uid", naudotojoId);
                cmd.Parameters.AddWithValue("@g", grupe);
            })?.ToString();
        }

        public static string PridetiDalyka(string naudotojoId, string grupesPavadinimas, string dalykas)
        {
            const string sql = "INSERT INTO grupiudalykai (naudotojai_id, grupes_pavadinimas, dalykas) VALUES (@uid, @g, @d); SELECT LAST_INSERT_ID();";
            return ExecuteScalar(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@uid", naudotojoId);
                cmd.Parameters.AddWithValue("@g", grupesPavadinimas);
                cmd.Parameters.AddWithValue("@d", dalykas);
            })?.ToString();
        }

        public static void UztikrintiDestytojoGrupeMapping(string naudotojoId, string grupesPavadinimas)
        {
            string updateSql = @"
                UPDATE priklausanciugrupiusarasas
                SET naudotojai_id = @uid
                WHERE priklausancios_grupes = @g
                  AND (naudotojai_id = '' OR naudotojai_id IS NULL)
                LIMIT 1;
            ";
            int updated = ExecuteNonQuery(updateSql, cmd =>
            {
                cmd.Parameters.AddWithValue("@uid", naudotojoId);
                cmd.Parameters.AddWithValue("@g", grupesPavadinimas);
            });
            if (updated > 0) return;

            string insertSql = "INSERT INTO priklausanciugrupiusarasas (naudotojai_id, priklausancios_grupes) VALUES (@uid, @g);";
            ExecuteNonQuery(insertSql, cmd =>
            {
                cmd.Parameters.AddWithValue("@uid", naudotojoId);
                cmd.Parameters.AddWithValue("@g", grupesPavadinimas);
            });
        }

        
        public static void SalintiGrupe(string grupe)
        {
            
            var studentRows = QueryList("SELECT studentai_id, naudotojai_id FROM studentusarasas WHERE grupe = @g;",
                cmd => cmd.Parameters.AddWithValue("@g", grupe),
                r => new { sid = r["studentai_id"].ToString(), uid = r["naudotojai_id"].ToString() });

            foreach (var s in studentRows)
            {
                ExecuteNonQuery("DELETE FROM pazymiusarasas WHERE studentai_id = @sid;", cmd => cmd.Parameters.AddWithValue("@sid", s.sid));
                ExecuteNonQuery("DELETE FROM studentusarasas WHERE studentai_id = @sid;", cmd => cmd.Parameters.AddWithValue("@sid", s.sid));
                ExecuteNonQuery("DELETE FROM naudotojusarasas WHERE naudotojai_id = @uid;", cmd => cmd.Parameters.AddWithValue("@uid", s.uid));
            }

            
            var subjectIds = QueryList("SELECT dalykai_id FROM grupiudalykai WHERE grupes_pavadinimas = @g;", cmd => cmd.Parameters.AddWithValue("@g", grupe), r => r["dalykai_id"].ToString());
            foreach (var did in subjectIds)
            {
                ExecuteNonQuery("DELETE FROM pazymiusarasas WHERE dalykai_id = @did;", cmd => cmd.Parameters.AddWithValue("@did", did));
            }
            ExecuteNonQuery("DELETE FROM grupiudalykai WHERE grupes_pavadinimas = @g;", cmd => cmd.Parameters.AddWithValue("@g", grupe));
            ExecuteNonQuery("DELETE FROM priklausanciugrupiusarasas WHERE priklausancios_grupes = @g;", cmd => cmd.Parameters.AddWithValue("@g", grupe));
        }

        public static void SalintiStudenta(string studentasId)
        {
            
            var uid = QuerySingle("SELECT naudotojai_id FROM studentusarasas WHERE studentai_id = @sid LIMIT 1;", cmd => cmd.Parameters.AddWithValue("@sid", studentasId), r => r["naudotojai_id"].ToString());
            ExecuteNonQuery("DELETE FROM pazymiusarasas WHERE studentai_id = @sid;", cmd => cmd.Parameters.AddWithValue("@sid", studentasId));
            ExecuteNonQuery("DELETE FROM studentusarasas WHERE studentai_id = @sid;", cmd => cmd.Parameters.AddWithValue("@sid", studentasId));
            if (!string.IsNullOrEmpty(uid))
            {
                ExecuteNonQuery("DELETE FROM naudotojusarasas WHERE naudotojai_id = @uid;", cmd => cmd.Parameters.AddWithValue("@uid", uid));
            }
        }

        public static void SalintiDestytoja(string naudotojaiId)
        {
            ExecuteNonQuery("DELETE FROM naudotojusarasas WHERE naudotojai_id = @uid;", cmd => cmd.Parameters.AddWithValue("@uid", naudotojaiId));
            ExecuteNonQuery("UPDATE priklausanciugrupiusarasas SET naudotojai_id = NULL WHERE naudotojai_id = @uid;", cmd => cmd.Parameters.AddWithValue("@uid", naudotojaiId));
            ExecuteNonQuery("UPDATE grupiudalykai SET naudotojai_id = NULL WHERE naudotojai_id = @uid;", cmd => cmd.Parameters.AddWithValue("@uid", naudotojaiId));
        }

        public static void SalintiDalyka(string dalykaiId)
        {
            ExecuteNonQuery("DELETE FROM pazymiusarasas WHERE dalykai_id = @did;", cmd => cmd.Parameters.AddWithValue("@did", dalykaiId));
            ExecuteNonQuery("DELETE FROM grupiudalykai WHERE dalykai_id = @did;", cmd => cmd.Parameters.AddWithValue("@did", dalykaiId));
        }
    }
}