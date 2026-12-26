using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace anasayfa
{
    public static class Oturum
    {
        public static int AktifKullaniciId { get; set; } = 0;
        public static string AktifKullaniciAdi { get; set; } = "";
        public static string AktifAdSoyad { get; set; } = "";
    }

    public sealed record KullaniciKaydi(
        int Id,
        string AdSoyad,
        string KullaniciAdi,
        string Eposta,
        string Sehir);

    public sealed class DolapKaydi
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string Ad { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string Renk { get; set; } = "";
        public string Sezon { get; set; } = "";
        public string Beden { get; set; } = "M";
        public string SonGiyilmeTarihi { get; set; } = "";
        public bool SatistaMi { get; set; }
        public byte[]? ResimBlob { get; set; }
    }

    public sealed class MarketKaydi
    {
        public int Id { get; set; }
        public int SaticiId { get; set; }
        public int? DolapUrunId { get; set; }
        public string Ad { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string Renk { get; set; } = "";
        public string Beden { get; set; } = "M";
        public decimal Fiyat { get; set; }
        public string SaticiEtiket { get; set; } = "";
        public byte[]? ResimBlob { get; set; }
        public string Durum { get; set; } = "Aktif";
    }

    public static class ReWearDb
    {
        public static readonly string DbPath =
            Path.Combine(AppContext.BaseDirectory, "rewear.db");

        public static string ConnectionString => $"Data Source={DbPath}";

        public static void Baslat()
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Kullanicilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad TEXT NOT NULL,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                Eposta TEXT NOT NULL UNIQUE,
                Sehir TEXT,
                SifreHash TEXT NOT NULL,
                OlusturmaTarihi TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS DolapUrunleri (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciId INTEGER NOT NULL,
                Ad TEXT NOT NULL,
                Kategori TEXT NOT NULL,
                Renk TEXT,
                Sezon TEXT,
                Beden TEXT DEFAULT 'M',
                ResimBlob BLOB,
                SonGiyilmeTarihi TEXT,
                SatistaMi INTEGER DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS MarketIlanlari (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                SaticiId INTEGER NOT NULL,
                DolapUrunId INTEGER,
                Ad TEXT NOT NULL,
                Kategori TEXT NOT NULL,
                Renk TEXT,
                Beden TEXT DEFAULT 'M',
                Fiyat REAL NOT NULL,
                SaticiEtiket TEXT,
                ResimBlob BLOB,
                Durum TEXT DEFAULT 'Aktif'
            );

            CREATE TABLE IF NOT EXISTS TakasTalepleri (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                GonderenId INTEGER NOT NULL,
                AliciId INTEGER NOT NULL,
                GonderenUrunId INTEGER NOT NULL,
                HedefIlanId INTEGER NOT NULL,
                NotMetni TEXT,
                Durum TEXT DEFAULT 'Beklemede',
                Tarih TEXT NOT NULL
            );";
                cmd.ExecuteNonQuery();
            }

            SutunYoksaEkle(conn, "DolapUrunleri", "Beden", "TEXT DEFAULT 'M'");
            SutunYoksaEkle(conn, "DolapUrunleri", "ResimBlob", "BLOB");
            SutunYoksaEkle(conn, "DolapUrunleri", "SonGiyilmeTarihi", "TEXT");
            SutunYoksaEkle(conn, "DolapUrunleri", "SatistaMi", "INTEGER DEFAULT 0");

            SutunYoksaEkle(conn, "MarketIlanlari", "DolapUrunId", "INTEGER");
            SutunYoksaEkle(conn, "MarketIlanlari", "Beden", "TEXT DEFAULT 'M'");
            SutunYoksaEkle(conn, "MarketIlanlari", "SaticiEtiket", "TEXT");
            SutunYoksaEkle(conn, "MarketIlanlari", "ResimBlob", "BLOB");
            SutunYoksaEkle(conn, "MarketIlanlari", "Durum", "TEXT DEFAULT 'Aktif'");
        }

        private static void SutunYoksaEkle(SqliteConnection conn, string tablo, string sutun, string tip)
        {
            var mevcutSutunlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using (var pragma = conn.CreateCommand())
            {
                pragma.CommandText = $"PRAGMA table_info({tablo});";
                using var reader = pragma.ExecuteReader();
                while (reader.Read())
                    mevcutSutunlar.Add(reader.GetString(1));
            }

            if (!mevcutSutunlar.Contains(sutun))
            {
                using var alter = conn.CreateCommand();
                alter.CommandText = $"ALTER TABLE {tablo} ADD COLUMN {sutun} {tip};";
                alter.ExecuteNonQuery();
            }
        }

        public static string SifreHashle(string sifre)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
            return Convert.ToHexString(bytes);
        }

        public static KullaniciKaydi? GirisYap(string kullaniciAdi, string sifre)
        {
            Baslat();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, AdSoyad, KullaniciAdi, Eposta, Sehir
                FROM Kullanicilar
                WHERE LOWER(KullaniciAdi) = LOWER($kadi) AND SifreHash = $hash
                LIMIT 1;";
            cmd.Parameters.AddWithValue("$kadi", kullaniciAdi.Trim());
            cmd.Parameters.AddWithValue("$hash", SifreHashle(sifre));

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new KullaniciKaydi(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? "" : reader.GetString(3),
                reader.IsDBNull(4) ? "" : reader.GetString(4));
        }

        public static KullaniciKaydi KullaniciKaydetVeyaGetir(
            string adSoyad,
            string kullaniciAdi,
            string eposta,
            string sehir,
            string sifre)
        {
            Baslat();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            string temizAd = adSoyad.Trim();
            string temizKadi = kullaniciAdi.Trim();
            string temizMail = eposta.Trim();
            string temizSehir = sehir.Trim();

            using (var sel = conn.CreateCommand())
            {
                sel.CommandText = @"
                    SELECT Id, AdSoyad, KullaniciAdi, Eposta, Sehir
                    FROM Kullanicilar
                    WHERE LOWER(KullaniciAdi) = LOWER($kadi) OR LOWER(Eposta) = LOWER($mail)
                    LIMIT 1;";
                sel.Parameters.AddWithValue("$kadi", temizKadi);
                sel.Parameters.AddWithValue("$mail", temizMail);

                using var reader = sel.ExecuteReader();
                if (reader.Read())
                {
                    return new KullaniciKaydi(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.IsDBNull(3) ? "" : reader.GetString(3),
                        reader.IsDBNull(4) ? "" : reader.GetString(4));
                }
            }

            using var ins = conn.CreateCommand();
            ins.CommandText = @"
                INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Eposta, Sehir, SifreHash, OlusturmaTarihi)
                VALUES ($ad, $kadi, $mail, $sehir, $hash, $tarih);
                SELECT last_insert_rowid();";
            ins.Parameters.AddWithValue("$ad", temizAd);
            ins.Parameters.AddWithValue("$kadi", temizKadi);
            ins.Parameters.AddWithValue("$mail", temizMail);
            ins.Parameters.AddWithValue("$sehir", temizSehir);
            ins.Parameters.AddWithValue("$hash", SifreHashle(sifre));
            ins.Parameters.AddWithValue("$tarih", DateTime.UtcNow.ToString("yyyy-MM-dd"));

            int id = Convert.ToInt32(ins.ExecuteScalar());
            return new KullaniciKaydi(id, temizAd, temizKadi, temizMail, temizSehir);
        }

        public static void VarsayilanDolabiHazirla(int kullaniciId)
        {
            Baslat();

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var countCmd = conn.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM DolapUrunleri WHERE KullaniciId = $uid;";
            countCmd.Parameters.AddWithValue("$uid", kullaniciId);
            long sayi = Convert.ToInt64(countCmd.ExecuteScalar());
            if (sayi > 0) return;

            var hazirDolap = new[]
            {
                ("Basic T-shirt", "Üst Giyim", "BEYAZ", "Yazlık", "S/M", -48),
                ("Krem Örgü Kazak", "Üst Giyim", "KREM", "Kışlık", "M", -30),
                ("Yüksek Bel Jean", "Alt Giyim", "MAVİ", "4 Mevsim", "36", -20),
                ("Dik Yaka Kaşe", "Dış Giyim", "SİYAH", "Kışlık", "M", -64),
                ("Trençkot", "Dış Giyim", "KREM", "Sonbahar", "S/M", -15),
                ("Deri Chelsea Bot", "Ayakkabı", "SİYAH", "Kışlık", "38", -92),
                ("Minimal Omuz Çantası", "Aksesuar", "BORDO", "4 Mevsim", "Tek Beden", -12)
            };

            foreach (var (ad, kat, renk, sezon, beden, gunFarki) in hazirDolap)
            {
                byte[] blob = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(kat, renk, ad);
                string sonGiyilme = DateTime.Today.AddDays(gunFarki).ToString("yyyy-MM-dd");

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO DolapUrunleri
                        (KullaniciId, Ad, Kategori, Renk, Sezon, Beden, ResimBlob, SonGiyilmeTarihi, SatistaMi)
                    VALUES
                        ($uid, $ad, $kat, $renk, $sezon, $beden, $blob, $tarih, 0);";
                cmd.Parameters.AddWithValue("$uid", kullaniciId);
                cmd.Parameters.AddWithValue("$ad", ad);
                cmd.Parameters.AddWithValue("$kat", kat);
                cmd.Parameters.AddWithValue("$renk", renk);
                cmd.Parameters.AddWithValue("$sezon", sezon);
                cmd.Parameters.AddWithValue("$beden", beden);
                cmd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = blob });
                cmd.Parameters.AddWithValue("$tarih", sonGiyilme);
                cmd.ExecuteNonQuery();
            }
        }

        public static void VarsayilanMarketIlanlariniHazirla()
        {
            Baslat();

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var countCmd = conn.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM MarketIlanlari;";
            long sayi = Convert.ToInt64(countCmd.ExecuteScalar());
            if (sayi > 0) return;

            var ilanlar = new[]
            {
                ("Oversize Bej Trençkot", "Dış Giyim", "BEJ", "S/M", 650m, "@selin.dolap"),
                ("Vintage Yüksek Bel Jean", "Alt Giyim", "MAVİ", "36", 320m, "@deniiz"),
                ("Krem Örgü Hırka", "Üst Giyim", "KREM", "M", 240m, "@melis.style"),
                ("Siyah Deri Loafer", "Ayakkabı", "SİYAH", "38", 480m, "@aysu_wear"),
                ("Bordo Baget Çanta", "Aksesuar", "BORDO", "Tek Beden", 190m, "@zeynep.k"),
                ("Çizgili Triko Kazak", "Üst Giyim", "LACİVERT", "S", 210m, "@ece.vintage")
            };

            foreach (var (ad, kat, renk, beden, fiyat, satici) in ilanlar)
            {
                byte[] blob = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(kat, renk, ad);

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO MarketIlanlari
                        (SaticiId, DolapUrunId, Ad, Kategori, Renk, Beden, Fiyat, SaticiEtiket, ResimBlob, Durum)
                    VALUES
                        (0, NULL, $ad, $kat, $renk, $beden, $fiyat, $satici, $blob, 'Aktif');";
                cmd.Parameters.AddWithValue("$ad", ad);
                cmd.Parameters.AddWithValue("$kat", kat);
                cmd.Parameters.AddWithValue("$renk", renk);
                cmd.Parameters.AddWithValue("$beden", beden);
                cmd.Parameters.AddWithValue("$fiyat", (double)fiyat);
                cmd.Parameters.AddWithValue("$satici", satici);
                cmd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = blob });
                cmd.ExecuteNonQuery();
            }
        }

        public static List<DolapKaydi> DolabiGetir(int kullaniciId, bool sadeceSatistaOlmayanlar = false)
        {
            VarsayilanDolabiHazirla(kullaniciId);
            var liste = new List<DolapKaydi>();

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sadeceSatistaOlmayanlar
                ? @"SELECT Id, KullaniciId, Ad, Kategori, Renk, Sezon, Beden, SonGiyilmeTarihi, SatistaMi, ResimBlob
                    FROM DolapUrunleri
                    WHERE KullaniciId = $uid AND IFNULL(SatistaMi, 0) = 0
                    ORDER BY Id DESC;"
                : @"SELECT Id, KullaniciId, Ad, Kategori, Renk, Sezon, Beden, SonGiyilmeTarihi, SatistaMi, ResimBlob
                    FROM DolapUrunleri
                    WHERE KullaniciId = $uid
                    ORDER BY Id DESC;";
            cmd.Parameters.AddWithValue("$uid", kullaniciId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string ad = reader.GetString(2);
                string kat = reader.GetString(3);
                string renk = reader.IsDBNull(4) ? "BELİRSİZ" : reader.GetString(4);

                byte[]? blob = reader.IsDBNull(9) ? null : (byte[])reader[9];
                if (blob == null || blob.Length == 0)
                {
                    blob = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(kat, renk, ad);
                    using var upd = conn.CreateCommand();
                    upd.CommandText = "UPDATE DolapUrunleri SET ResimBlob = $blob WHERE Id = $id;";
                    upd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = blob });
                    upd.Parameters.AddWithValue("$id", id);
                    upd.ExecuteNonQuery();
                }

                liste.Add(new DolapKaydi
                {
                    Id = id,
                    KullaniciId = reader.GetInt32(1),
                    Ad = ad,
                    Kategori = kat,
                    Renk = renk,
                    Sezon = reader.IsDBNull(5) ? "4 Mevsim" : reader.GetString(5),
                    Beden = reader.IsDBNull(6) ? "M" : reader.GetString(6),
                    SonGiyilmeTarihi = reader.IsDBNull(7) ? "" : reader.GetString(7),
                    SatistaMi = !reader.IsDBNull(8) && reader.GetInt32(8) == 1,
                    ResimBlob = blob
                });
            }

            return liste;
        }
        public static void SatistanKaldir(int ilanId, int kullaniciId)
        {
            Baslat();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var tx = conn.BeginTransaction();

            int? dolapUrunId = null;
            using (var sel = conn.CreateCommand())
            {
                sel.Transaction = tx;
                sel.CommandText = @"
            SELECT DolapUrunId
            FROM MarketIlanlari
            WHERE Id = $id AND SaticiId = $uid AND Durum = 'Aktif';";
                sel.Parameters.AddWithValue("$id", ilanId);
                sel.Parameters.AddWithValue("$uid", kullaniciId);
                var val = sel.ExecuteScalar();
                if (val != null && val != DBNull.Value)
                    dolapUrunId = Convert.ToInt32(val);
            }

            using (var updIlan = conn.CreateCommand())
            {
                updIlan.Transaction = tx;
                updIlan.CommandText = @"
            UPDATE MarketIlanlari
            SET Durum = 'Kaldirildi'
            WHERE Id = $id AND SaticiId = $uid;";
                updIlan.Parameters.AddWithValue("$id", ilanId);
                updIlan.Parameters.AddWithValue("$uid", kullaniciId);
                updIlan.ExecuteNonQuery();
            }

            if (dolapUrunId.HasValue)
            {
                using var updDolap = conn.CreateCommand();
        {
                    updDolap.Transaction = tx;
                    updDolap.CommandText = @"
                UPDATE DolapUrunleri
                SET SatistaMi = 0
                WHERE Id = $did AND KullaniciId = $uid;";
                    updDolap.Parameters.AddWithValue("$did", dolapUrunId.Value);
                    updDolap.Parameters.AddWithValue("$uid", kullaniciId);
                    updDolap.ExecuteNonQuery();
                }
            }

            tx.Commit();
        }

        public static List<DolapKaydi> SonEklenenleriGetir(int kullaniciId, int adet = 4)
        {
            return DolabiGetir(kullaniciId)
                .OrderByDescending(x => x.Id)
                .Take(adet)
                .ToList();
        }

        public static void ProfilGuncelle(int kullaniciId, string adSoyad, string kullaniciAdi, string eposta, string sehir, string hakkimda)
        {
            Baslat();
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            SutunYoksaEkle(conn, "Kullanicilar", "Hakkimda", "TEXT");

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
        UPDATE Kullanicilar
        SET AdSoyad = $ad,
            KullaniciAdi = $kadi,
            Eposta = $mail,
            Sehir = $sehir,
            Hakkimda = $hakkimda
        WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$ad", adSoyad.Trim());
            cmd.Parameters.AddWithValue("$kadi", kullaniciAdi.Trim());
            cmd.Parameters.AddWithValue("$mail", eposta.Trim());
            cmd.Parameters.AddWithValue("$sehir", sehir.Trim());
            cmd.Parameters.AddWithValue("$hakkimda", hakkimda.Trim());
            cmd.Parameters.AddWithValue("$id", kullaniciId);
            cmd.ExecuteNonQuery();
        }

        public static List<MarketKaydi> AktifMarketIlanlariniGetir()
        {
            VarsayilanMarketIlanlariniHazirla();
            var liste = new List<MarketKaydi>();

            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, SaticiId, DolapUrunId, Ad, Kategori, Renk, Beden, Fiyat, SaticiEtiket, ResimBlob, Durum
                FROM MarketIlanlari
                WHERE Durum = 'Aktif'
                ORDER BY Id DESC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                string ad = reader.GetString(3);
                string kat = reader.GetString(4);
                string renk = reader.IsDBNull(5) ? "BELİRSİZ" : reader.GetString(5);

                byte[]? blob = reader.IsDBNull(9) ? null : (byte[])reader[9];
                if (blob == null || blob.Length == 0)
                {
                    blob = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(kat, renk, ad);
                    using var upd = conn.CreateCommand();
                    upd.CommandText = "UPDATE MarketIlanlari SET ResimBlob = $blob WHERE Id = $id;";
                    upd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = blob });
                    upd.Parameters.AddWithValue("$id", id);
                    upd.ExecuteNonQuery();
                }

                liste.Add(new MarketKaydi
                {
                    Id = id,
                    SaticiId = reader.GetInt32(1),
                    DolapUrunId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    Ad = ad,
                    Kategori = kat,
                    Renk = renk,
                    Beden = reader.IsDBNull(6) ? "M" : reader.GetString(6),
                    Fiyat = Convert.ToDecimal(reader.GetDouble(7)),
                    SaticiEtiket = reader.IsDBNull(8) ? "@rewear" : reader.GetString(8),
                    ResimBlob = blob,
                    Durum = reader.GetString(10)
                });
            }

            return liste;
        }
    }
}