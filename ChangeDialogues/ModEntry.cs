using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace ChangeDialogues
{
    public class ModEntry : Mod
    {
        public static IModHelper helper;
        public ModConfig Config;
        public bool islangready;
        public readonly string[] genderchoices = new string[] { "Female", "Male" };
        public string[] characterfiles = Array.Empty<string>();
        public string[] portraitfiles = Array.Empty<string>();
        public static Dictionary<string, string> Portraits = new() { };
        public static Dictionary<string, string> Sprites = new() { };
        public static string lang = "";
        public readonly string[] razolynstringchoices = new string[] { "Yes", "No" };
        public readonly string[] verorrob = new string[] { "Veronica", "Robin" };
        public static readonly string[] villagersnames = new string[] { "Abigail", "Acorn", "Aguar", "Alesia", "Alex", "Alissa", "Andy", "Anton", "Apples", "Ariah", "Bachelorettes", "Bachelors", "Bear", "Belinda", "Bert", "Birdie", "Blair", "Bliss", "Bouncer", "Bryle", "Camilla", "Carmen", "Caroline", "Claire", "Clint", "Corine", "Daia", "Demetrius", "Dusty", "Dwarf", "Elliott", "Emily", "Evelyn", "Ezekiel", "Faye", "Fizz", "Flor", "Freddie", "George", "Gil", "GilSprite", "Governor", "Grandpa", "Gunther", "GuntherSilvian", "Gus", "Haley", "Harvey", "Helen", "Henchman", "Ian", "Irene", "Isaac", "Jadu", "Jas", "Jeric", "Jio", "Jodi", "Jolyne", "June", "Keahi", "Kenneth", "Kent", "Kiarra", "Kimpoi", "Kiwi", "Krobus", "Lance", "Leah", "Lenny", "Leo", "Lewis", "Linus", "Lola", "Lorenzo", "Louie", "Maddie", "Magnus", "Maive", "Malaya", "Mariner", "Marlon", "MarlonFay", "Marnie", "Martin", "Maru", "Morgan", "Morris", "MorrisTod", "MrQi", "Naomi", "Olga", "Olivia", "Pam", "ParrotBoy", "Paula", "Peaches", "Penny", "Philip", "Pierre", "Pika", "Pipo", "Player", "Raeriyala", "Razolyn", "Richard", "Robin", "SafariGuy", "Sam", "Sandy", "Sari", "Scarlett", "Sean", "Sebastian", "Shane", "Shanice", "Shiro", "Snail", "Sonny", "Sophia", "Spouse", "Susan", "Torts", "Trinnie", "Undreya", "Veronica", "Victor", "Vincent", "Welwick", "Willy", "Witch", "Wizard", "Worms", "Ysabelle", "Yuuma", "Zayne" };
        public static readonly Dictionary<string, string> languagenames = new()
        {
            { "AbigailFemaleNamede", "Abigail" }, { "AbigailMaleNamede", "Abimelech" }, { "AbigailFemaleNameen", "Abigail" }, { "AbigailMaleNameen", "Abimelech" }, { "AbigailFemaleNamees", "Abigail" }, { "AbigailMaleNamees", "Abimelech" }, { "AbigailFemaleNamefr", "Abigail" }, { "AbigailMaleNamefr", "Abimelech" }, { "AbigailFemaleNamehu", "Abigail" }, { "AbigailMaleNamehu", "Abimelech" }, { "AbigailFemaleNameit", "Abigail" }, { "AbigailMaleNameit", "Abimelech" }, { "AbigailFemaleNameja", "アビゲイル" }, { "AbigailMaleNameja", "アビメレク" }, { "AbigailFemaleNameko", "애비게일" }, { "AbigailMaleNameko", "아비멜렉" }, { "AbigailFemaleNamept", "Abigail" }, { "AbigailMaleNamept", "Abimelech" }, { "AbigailFemaleNameru", "Абигейл" }, { "AbigailMaleNameru", "Авимелех" }, { "AbigailFemaleNametr", "Abigail" }, { "AbigailMaleNametr", "Abimelech" }, { "AbigailFemaleNamezh", "阿比盖尔" }, { "AbigailMaleNamezh", "亚比米勒" },
            { "AbigailFemaleNicknamede", "Abby" }, { "AbigailMaleNicknamede", "Abby" }, { "AbigailFemaleNicknameen", "Abby" }, { "AbigailMaleNicknameen", "Abby" }, { "AbigailFemaleNicknamees", "Abby" }, { "AbigailMaleNicknamees", "Abby" }, { "AbigailFemaleNicknamefr", "Abby" }, { "AbigailMaleNicknamefr", "Abby" }, { "AbigailFemaleNicknamehu", "Abby" }, { "AbigailMaleNicknamehu", "Abby" }, { "AbigailFemaleNicknameit", "Abby" }, { "AbigailMaleNicknameit", "Abby" }, { "AbigailFemaleNicknameja", "アビー" }, { "AbigailMaleNicknameja", "アビー" }, { "AbigailFemaleNicknameko", "애비" }, { "AbigailMaleNicknameko", "애비" }, { "AbigailFemaleNicknamept", "Abby" }, { "AbigailMaleNicknamept", "Abby" }, { "AbigailFemaleNicknameru", "Эбби" }, { "AbigailMaleNicknameru", "Эбби" }, { "AbigailFemaleNicknametr", "Abby" }, { "AbigailMaleNicknametr", "Abby" }, { "AbigailFemaleNicknamezh", "艾比" }, { "AbigailMaleNicknamezh", "艾比" },
            { "AcornFemaleNamede", "Kleine Eichel" }, { "AcornMaleNamede", "Kleine Eichel" }, { "AcornFemaleNameen", "Lil Acorn" }, { "AcornMaleNameen", "Lil Acorn" }, { "AcornFemaleNamees", "Bellota" }, { "AcornMaleNamees", "Bellota" }, { "AcornFemaleNamefr", "Petit Gland" }, { "AcornMaleNamefr", "Petit Gland" }, { "AcornFemaleNamehu", "Kis Makk" }, { "AcornMaleNamehu", "Kis Makk" }, { "AcornFemaleNameit", "Piccola Ghianda" }, { "AcornMaleNameit", "Piccola Ghianda" }, { "AcornFemaleNameja", "小さなどんぐり" }, { "AcornMaleNameja", "小さなどんぐり" }, { "AcornFemaleNameko", "작은 도토리" }, { "AcornMaleNameko", "작은 도토리" }, { "AcornFemaleNamept", "Bolota" }, { "AcornMaleNamept", "Bolota" }, { "AcornFemaleNameru", "Маленький желудь" }, { "AcornMaleNameru", "Маленький желудь" }, { "AcornFemaleNametr", "küçük meşe palamudu" }, { "AcornMaleNametr", "küçük meşe palamudu" }, { "AcornFemaleNamezh", "小橡子" }, { "AcornMaleNamezh", "小橡子" },
            { "AguarFemaleNamede", "Agnes" }, { "AguarMaleNamede", "Aguar" }, { "AguarFemaleNameen", "Agnes" }, { "AguarMaleNameen", "Aguar" }, { "AguarFemaleNamees", "Agnes" }, { "AguarMaleNamees", "Aguar" }, { "AguarFemaleNamefr", "Agnes" }, { "AguarMaleNamefr", "Aguar" }, { "AguarFemaleNamehu", "Agnes" }, { "AguarMaleNamehu", "Aguar" }, { "AguarFemaleNameit", "Agnes" }, { "AguarMaleNameit", "Aguar" }, { "AguarFemaleNameja", "アグネス" }, { "AguarMaleNameja", "アグアル" }, { "AguarFemaleNameko", "아그네스" }, { "AguarMaleNameko", "아과르" }, { "AguarFemaleNamept", "Agnes" }, { "AguarMaleNamept", "Aguar" }, { "AguarFemaleNameru", "Агнес" }, { "AguarMaleNameru", "Агуар" }, { "AguarFemaleNametr", "Agnes" }, { "AguarMaleNametr", "Aguar" }, { "AguarFemaleNamezh", "艾格尼丝" }, { "AguarMaleNamezh", "阿瓜尔" },
            { "AlesiaFemaleNamede", "Alesia" }, { "AlesiaMaleNamede", "Alan" }, { "AlesiaFemaleNameen", "Alesia" }, { "AlesiaMaleNameen", "Alan" }, { "AlesiaFemaleNamees", "Alesia" }, { "AlesiaMaleNamees", "Alan" }, { "AlesiaFemaleNamefr", "Alesia" }, { "AlesiaMaleNamefr", "Alan" }, { "AlesiaFemaleNamehu", "Alesia" }, { "AlesiaMaleNamehu", "Alan" }, { "AlesiaFemaleNameit", "Alesia" }, { "AlesiaMaleNameit", "Alan" }, { "AlesiaFemaleNameja", "アレシア" }, { "AlesiaMaleNameja", "アラン" }, { "AlesiaFemaleNameko", "알레시아" }, { "AlesiaMaleNameko", "앨런" }, { "AlesiaFemaleNamept", "Alesia" }, { "AlesiaMaleNamept", "Alan" }, { "AlesiaFemaleNameru", "Алесия" }, { "AlesiaMaleNameru", "Алан" }, { "AlesiaFemaleNametr", "Alesia" }, { "AlesiaMaleNametr", "Alan" }, { "AlesiaFemaleNamezh", "阿莱西亚" }, { "AlesiaMaleNamezh", "艾伦" },
            { "AlexFemaleNamede", "Alex" }, { "AlexMaleNamede", "Alex" }, { "AlexFemaleNameen", "Alex" }, { "AlexMaleNameen", "Alex" }, { "AlexFemaleNamees", "Alex" }, { "AlexMaleNamees", "Alex" }, { "AlexFemaleNamefr", "Alex" }, { "AlexMaleNamefr", "Alex" }, { "AlexFemaleNamehu", "Alex" }, { "AlexMaleNamehu", "Alex" }, { "AlexFemaleNameit", "Alex" }, { "AlexMaleNameit", "Alex" }, { "AlexFemaleNameja", "アレックス" }, { "AlexMaleNameja", "アレックス" }, { "AlexFemaleNameko", "알렉스" }, { "AlexMaleNameko", "알렉스" }, { "AlexFemaleNamept", "Alex" }, { "AlexMaleNamept", "Alex" }, { "AlexFemaleNameru", "Алекс" }, { "AlexMaleNameru", "Алекс" }, { "AlexFemaleNametr", "Alex" }, { "AlexMaleNametr", "Alex" }, { "AlexFemaleNamezh", "爱丽克丝" }, { "AlexMaleNamezh", "亚历克斯" },
            { "AlissaFemaleNamede", "Alissa" }, { "AlissaMaleNamede", "Alesio" }, { "AlissaFemaleNameen", "Alissa" }, { "AlissaMaleNameen", "Alesio" }, { "AlissaFemaleNamees", "Alissa" }, { "AlissaMaleNamees", "Alesio" }, { "AlissaFemaleNamefr", "Alissa" }, { "AlissaMaleNamefr", "Alesio" }, { "AlissaFemaleNamehu", "Alissa" }, { "AlissaMaleNamehu", "Alesio" }, { "AlissaFemaleNameit", "Alissa" }, { "AlissaMaleNameit", "Alesio" }, { "AlissaFemaleNameja", "アリッサ" }, { "AlissaMaleNameja", "アレシオ" }, { "AlissaFemaleNameko", "알리사" }, { "AlissaMaleNameko", "알레시오" }, { "AlissaFemaleNamept", "Alissa" }, { "AlissaMaleNamept", "Alesio" }, { "AlissaFemaleNameru", "Алисса" }, { "AlissaMaleNameru", "Алезио" }, { "AlissaFemaleNametr", "Alissa" }, { "AlissaMaleNametr", "Alesio" }, { "AlissaFemaleNamezh", "阿丽莎" }, { "AlissaMaleNamezh", "阿莱西奥" },
            { "AndyFemaleNamede", "Andrea" }, { "AndyMaleNamede", "Andy" }, { "AndyFemaleNameen", "Andrea" }, { "AndyMaleNameen", "Andy" }, { "AndyFemaleNamees", "Andrea" }, { "AndyMaleNamees", "Andy" }, { "AndyFemaleNamefr", "Andrea" }, { "AndyMaleNamefr", "Andy" }, { "AndyFemaleNamehu", "Andrea" }, { "AndyMaleNamehu", "Andy" }, { "AndyFemaleNameit", "Andrea" }, { "AndyMaleNameit", "Andy" }, { "AndyFemaleNameja", "アンドレア" }, { "AndyMaleNameja", "アンディ" }, { "AndyFemaleNameko", "안드레아" }, { "AndyMaleNameko", "앤디" }, { "AndyFemaleNamept", "Andrea" }, { "AndyMaleNamept", "Andy" }, { "AndyFemaleNameru", "Андреа" }, { "AndyMaleNameru", "Энди" }, { "AndyFemaleNametr", "Andrea" }, { "AndyMaleNametr", "Andy" }, { "AndyFemaleNamezh", "安德烈娅" }, { "AndyMaleNamezh", "安迪" },
            { "AntonFemaleNamede", "Antonella" }, { "AntonMaleNamede", "Anton" }, { "AntonFemaleNameen", "Antonella" }, { "AntonMaleNameen", "Anton" }, { "AntonFemaleNamees", "Antonella" }, { "AntonMaleNamees", "Anton" }, { "AntonFemaleNamefr", "Antonella" }, { "AntonMaleNamefr", "Anton" }, { "AntonFemaleNamehu", "Antonella" }, { "AntonMaleNamehu", "Anton" }, { "AntonFemaleNameit", "Antonella" }, { "AntonMaleNameit", "Anton" }, { "AntonFemaleNameja", "アントネッラ" }, { "AntonMaleNameja", "アントン" }, { "AntonFemaleNameko", "안토넬라" }, { "AntonMaleNameko", "안톤" }, { "AntonFemaleNamept", "Antonella" }, { "AntonMaleNamept", "Anton" }, { "AntonFemaleNameru", "Антонелла" }, { "AntonMaleNameru", "Антон" }, { "AntonFemaleNametr", "Antonella" }, { "AntonMaleNametr", "Anton" }, { "AntonFemaleNamezh", "安东内拉" }, { "AntonMaleNamezh", "安东" },
            { "AriahFemaleNamede", "Ariah" }, { "AriahMaleNamede", "Aaron" }, { "AriahFemaleNameen", "Ariah" }, { "AriahMaleNameen", "Aaron" }, { "AriahFemaleNamees", "Ariah" }, { "AriahMaleNamees", "Aaron" }, { "AriahFemaleNamefr", "Ariah" }, { "AriahMaleNamefr", "Aaron" }, { "AriahFemaleNamehu", "Ariah" }, { "AriahMaleNamehu", "Aaron" }, { "AriahFemaleNameit", "Ariah" }, { "AriahMaleNameit", "Aaron" }, { "AriahFemaleNameja", "アリア" }, { "AriahMaleNameja", "アーロン" }, { "AriahFemaleNameko", "아리아" }, { "AriahMaleNameko", "아론" }, { "AriahFemaleNamept", "Ariah" }, { "AriahMaleNamept", "Aaron" }, { "AriahFemaleNameru", "Ария" }, { "AriahMaleNameru", "Аарон" }, { "AriahFemaleNametr", "Ariah" }, { "AriahMaleNametr", "Aaron" }, { "AriahFemaleNamezh", "阿里亚" }, { "AriahMaleNamezh", "亚伦" },
            { "ApplesFemaleNamede", "Äpfel" }, { "ApplesMaleNamede", "Äpfel" }, { "ApplesFemaleNameen", "Apples" }, { "ApplesMaleNameen", "Apples" }, { "ApplesFemaleNamees", "Manzanas" }, { "ApplesMaleNamees", "Manzanas" }, { "ApplesFemaleNamefr", "Pommes" }, { "ApplesMaleNamefr", "Pommes" }, { "BearFemaleNamefr", "Ours" }, { "ApplesFemaleNamehu", "Almák" }, { "ApplesMaleNamehu", "Almák" }, { "ApplesFemaleNameit", "Mele" }, { "ApplesMaleNameit", "Mele" }, { "ApplesFemaleNameja", "りんご" }, { "ApplesMaleNameja", "りんご" }, { "ApplesFemaleNameko", "사과" }, { "ApplesMaleNameko", "사과" }, { "ApplesFemaleNamept", "Maçãs" }, { "ApplesMaleNamept", "Maçãs" }, { "ApplesFemaleNameru", "Яблоки" }, { "ApplesMaleNameru", "Яблоки" }, { "ApplesFemaleNametr", "Elmalar" }, { "ApplesMaleNametr", "Elmalar" }, { "ApplesFemaleNamezh", "苹果" }, { "ApplesMaleNamezh", "苹果" },
            { "BearFemaleNamede", "Bärin" }, { "BearMaleNamede", "Bär" }, { "BearFemaleNameen", "Bear" }, { "BearMaleNameen", "Bear" }, { "BearFemaleNamees", "Osa" }, { "BearMaleNamees", "Oso" }, { "BearMaleNamefr", "Ours" }, { "BearFemaleNamehu", "Medve" }, { "BearMaleNamehu", "Medve" }, { "BearFemaleNameit", "Orso" }, { "BearMaleNameit", "Orso" }, { "BearFemaleNameja", "くま" }, { "BearMaleNameja", "クマ" }, { "BearFemaleNameko", "곰" }, { "BearMaleNameko", "곰" }, { "BearFemaleNamept", "Urso" }, { "BearMaleNamept", "Ursa" }, { "BearFemaleNameru", "нести" }, { "BearMaleNameru", "Медведь" }, { "BearFemaleNametr", "Ayı" }, { "BearMaleNametr", "Ayı" }, { "BearFemaleNamezh", "熊" }, { "BearMaleNamezh", "熊" },
            { "BelindaFemaleNamede", "Belinda" }, { "BelindaMaleNamede", "Belindo" }, { "BelindaFemaleNameen", "Belinda" }, { "BelindaMaleNameen", "Belindo" }, { "BelindaFemaleNamees", "Belinda" }, { "BelindaMaleNamees", "Belindo" }, { "BelindaFemaleNamefr", "Belinda" }, { "BelindaMaleNamefr", "Belindo" }, { "BelindaFemaleNamehu", "Belinda" }, { "BelindaMaleNamehu", "Belindo" }, { "BelindaFemaleNameit", "Belinda" }, { "BelindaMaleNameit", "Belindo" }, { "BelindaFemaleNameja", "ベリンダ" }, { "BelindaMaleNameja", "ベリンド" }, { "BelindaFemaleNameko", "벨린다" }, { "BelindaMaleNameko", "벨린도" }, { "BelindaFemaleNamept", "Belinda" }, { "BelindaMaleNamept", "Belindo" }, { "BelindaFemaleNameru", "Белинда" }, { "BelindaMaleNameru", "Белиндо" }, { "BelindaFemaleNametr", "Belinda" }, { "BelindaMaleNametr", "Belindo" }, { "BelindaFemaleNamezh", "贝琳达" }, { "BelindaMaleNamezh", "贝林多" },
            { "BertFemaleNamede", "Berta" }, { "BertMaleNamede", "Bert" }, { "BertFemaleNameen", "Berta" }, { "BertMaleNameen", "Bert" }, { "BertFemaleNamees", "Berta" }, { "BertMaleNamees", "Bert" }, { "BertFemaleNamefr", "Berta" }, { "BertMaleNamefr", "Bert" }, { "BertFemaleNamehu", "Berta" }, { "BertMaleNamehu", "Bert" }, { "BertFemaleNameit", "Berta" }, { "BertMaleNameit", "Bert" }, { "BertFemaleNameja", "ベルタ" }, { "BertMaleNameja", "バート" }, { "BertFemaleNameko", "베르타" }, { "BertMaleNameko", "버트" }, { "BertFemaleNamept", "Berta" }, { "BertMaleNamept", "Bert" }, { "BertFemaleNameru", "Берта" }, { "BertMaleNameru", "Берт" }, { "BertFemaleNametr", "Berta" }, { "BertMaleNametr", "Bert" }, { "BertFemaleNamezh", "贝尔塔" }, { "BertMaleNamezh", "伯特" },
            { "BirdieFemaleNamede", "Birdie" }, { "BirdieMaleNamede", "Birdie" }, { "BirdieFemaleNameen", "Birdie" }, { "BirdieMaleNameen", "Birdie" }, { "BirdieFemaleNamees", "Birdie" }, { "BirdieMaleNamees", "Birdie" }, { "BirdieFemaleNamefr", "Birdie" }, { "BirdieMaleNamefr", "Birdie" }, { "BirdieFemaleNamehu", "Birdie" }, { "BirdieMaleNamehu", "Birdie" }, { "BirdieFemaleNameit", "Birdie" }, { "BirdieMaleNameit", "Birdie" }, { "BirdieFemaleNameja", "クマ" }, { "BirdieMaleNameja", "バーディー" }, { "BirdieFemaleNameko", "버디" }, { "BirdieMaleNameko", "버디" }, { "BirdieFemaleNamept", "Passarinha" }, { "BirdieMaleNamept", "Passarinho" }, { "BirdieFemaleNameru", "Пташка" }, { "BirdieMaleNameru", "Пташка" }, { "BirdieFemaleNametr", "Birdie" }, { "BirdieMaleNametr", "Birdie" }, { "BirdieFemaleNamezh", "贝啼" }, { "BirdieMaleNamezh", "贝啼" },
            { "BlairFemaleNamede", "Blair" }, { "BlairMaleNamede", "Blaine" }, { "BlairFemaleNameen", "Blair" }, { "BlairMaleNameen", "Blaine" }, { "BlairFemaleNamees", "Blair" }, { "BlairMaleNamees", "Blaine" }, { "BlairFemaleNamefr", "Blair" }, { "BlairMaleNamefr", "Blaine" }, { "BlairFemaleNamehu", "Blair" }, { "BlairMaleNamehu", "Blaine" }, { "BlairFemaleNameit", "Blair" }, { "BlairMaleNameit", "Blaine" }, { "BlairFemaleNameja", "ブレア" }, { "BlairMaleNameja", "ブレイン" }, { "BlairFemaleNameko", "블레어" }, { "BlairMaleNameko", "블레인" }, { "BlairFemaleNamept", "Blair" }, { "BlairMaleNamept", "Blaine" }, { "BlairFemaleNameru", "Блэр" }, { "BlairMaleNameru", "Блейн" }, { "BlairFemaleNametr", "Blair" }, { "BlairMaleNametr", "Blaine" }, { "BlairFemaleNamezh", "布莱尔" }, { "BlairMaleNamezh", "布莱恩" },
            { "BlissFemaleNamede", "Bliss" }, { "BlissMaleNamede", "Blake" }, { "BlissFemaleNameen", "Bliss" }, { "BlissMaleNameen", "Blake" }, { "BlissFemaleNamees", "Bliss" }, { "BlissMaleNamees", "Blake" }, { "BlissFemaleNamefr", "Bliss" }, { "BlissMaleNamefr", "Blake" }, { "BlissFemaleNamehu", "Bliss" }, { "BlissMaleNamehu", "Blake" }, { "BlissFemaleNameit", "Bliss" }, { "BlissMaleNameit", "Blake" }, { "BlissFemaleNameja", "至福" }, { "BlissMaleNameja", "ブレイク" }, { "BlissFemaleNameko", "행복" }, { "BlissMaleNameko", "블레이크" }, { "BlissFemaleNamept", "Bliss" }, { "BlissMaleNamept", "Blake" }, { "BlissFemaleNameru", "Блаженство" }, { "BlissMaleNameru", "Блейк" }, { "BlissFemaleNametr", "Bliss" }, { "BlissMaleNametr", "Blake" }, { "BlissFemaleNamezh", "极乐" }, { "BlissMaleNamezh", "布莱克" },
            { "BouncerFemaleNamede", "Türsteherin" }, { "BouncerMaleNamede", "Türsteher" }, { "BouncerFemaleNameen", "Bouncer" }, { "BouncerMaleNameen", "Bouncer" }, { "BouncerFemaleNamees", "Matona" }, { "BouncerMaleNamees", "Matón" }, { "BouncerFemaleNamefr", "Bravade" }, { "BouncerMaleNamefr", "Videur" }, { "BouncerFemaleNamehu", "Hősködés" }, { "BouncerMaleNamehu", "Kidobóember" }, { "BouncerFemaleNameit", "Spavalderia" }, { "BouncerMaleNameit", "Buttafuori" }, { "BouncerFemaleNameja", "ブラバド" }, { "BouncerMaleNameja", "用心棒" }, { "BouncerFemaleNameko", "여자 수위" }, { "BouncerMaleNameko", "문지기" }, { "BouncerFemaleNamept", "Segurança" }, { "BouncerMaleNamept", "Segurança" }, { "BouncerFemaleNameru", "Бравада" }, { "BouncerMaleNameru", "Вышибала" }, { "BouncerFemaleNametr", "Koruma" }, { "BouncerMaleNametr", "Koruma" }, { "BouncerFemaleNamezh", "虚张声势" }, { "BouncerMaleNamezh", "门卫" },
            { "BryleFemaleNamede", "Braelyn" }, { "BryleMaleNamede", "Bryle" }, { "BryleFemaleNameen", "Braelyn" }, { "BryleMaleNameen", "Bryle" }, { "BryleFemaleNamees", "Braelyn" }, { "BryleMaleNamees", "Bryle" }, { "BryleFemaleNamefr", "Braelyn" }, { "BryleMaleNamefr", "Bryle" }, { "BryleFemaleNamehu", "Braelyn" }, { "BryleMaleNamehu", "Bryle" }, { "BryleFemaleNameit", "Braelyn" }, { "BryleMaleNameit", "Bryle" }, { "BryleFemaleNameja", "ブレリン" }, { "BryleMaleNameja", "ブライル" }, { "BryleFemaleNameko", "브레이린" }, { "BryleMaleNameko", "브라이얼" }, { "BryleFemaleNamept", "Braelyn" }, { "BryleMaleNamept", "Bryle" }, { "BryleFemaleNameru", "Брейлин" }, { "BryleMaleNameru", "Брайл" }, { "BryleFemaleNametr", "Braelyn" }, { "BryleMaleNametr", "Bryle" }, { "BryleFemaleNamezh", "布雷琳" }, { "BryleMaleNamezh", "布赖尔" },
            { "CamillaFemaleNamede", "Camilla" }, { "CamillaMaleNamede", "Camilo" }, { "CamillaFemaleNameen", "Camilla" }, { "CamillaMaleNameen", "Camilo" }, { "CamillaFemaleNamees", "Camilla" }, { "CamillaMaleNamees", "Camilo" }, { "CamillaFemaleNamefr", "Camilla" }, { "CamillaMaleNamefr", "Camilo" }, { "CamillaFemaleNamehu", "Camilla" }, { "CamillaMaleNamehu", "Camilo" }, { "CamillaFemaleNameit", "Camilla" }, { "CamillaMaleNameit", "Camilo" }, { "CamillaFemaleNameja", "カミラ" }, { "CamillaMaleNameja", "カミロ" }, { "CamillaFemaleNameko", "카밀라" }, { "CamillaMaleNameko", "카밀로" }, { "CamillaFemaleNamept", "Camilla" }, { "CamillaMaleNamept", "Camilo" }, { "CamillaFemaleNameru", "Камилла" }, { "CamillaMaleNameru", "Камило" }, { "CamillaFemaleNametr", "Camilla" }, { "CamillaMaleNametr", "Camilo" }, { "CamillaFemaleNamezh", "卡米拉" }, { "CamillaMaleNamezh", "卡米洛" },
            { "CarmenFemaleNamede", "Carmen" }, { "CarmenMaleNamede", "Carlos" }, { "CarmenFemaleNameen", "Carmen" }, { "CarmenMaleNameen", "Carlos" }, { "CarmenFemaleNamees", "Carmen" }, { "CarmenMaleNamees", "Carlos" }, { "CarmenFemaleNamefr", "Carmen" }, { "CarmenMaleNamefr", "Carlos" }, { "CarmenFemaleNamehu", "Carmen" }, { "CarmenMaleNamehu", "Carlos" }, { "CarmenFemaleNameit", "Carmen" }, { "CarmenMaleNameit", "Carlos" }, { "CarmenFemaleNameja", "カルメン" }, { "CarmenMaleNameja", "カルロス" }, { "CarmenFemaleNameko", "카르멘" }, { "CarmenMaleNameko", "카를로스" }, { "CarmenFemaleNamept", "Carmen" }, { "CarmenMaleNamept", "Carlos" }, { "CarmenFemaleNameru", "Кармен" }, { "CarmenMaleNameru", "Карлос" }, { "CarmenFemaleNametr", "Carmen" }, { "CarmenMaleNametr", "Carlos" }, { "CarmenFemaleNamezh", "卡门" }, { "CarmenMaleNamezh", "卡洛斯" },
            { "CarolineFemaleNamede", "Caroline" }, { "CarolineMaleNamede", "Carl" }, { "CarolineFemaleNameen", "Caroline" }, { "CarolineMaleNameen", "Carl" }, { "CarolineFemaleNamees", "Caroline" }, { "CarolineMaleNamees", "Carl" }, { "CarolineFemaleNamefr", "Caroline" }, { "CarolineMaleNamefr", "Carl" }, { "CarolineFemaleNamehu", "Caroline" }, { "CarolineMaleNamehu", "Carl" }, { "CarolineFemaleNameit", "Caroline" }, { "CarolineMaleNameit", "Carl" }, { "CarolineFemaleNameja", "キャロライン" }, { "CarolineMaleNameja", "カール" }, { "CarolineFemaleNameko", "캐롤라인" }, { "CarolineMaleNameko", "칼" }, { "CarolineFemaleNamept", "Caroline" }, { "CarolineMaleNamept", "Carl" }, { "CarolineFemaleNameru", "Кэролайн" }, { "CarolineMaleNameru", "Карл" }, { "CarolineFemaleNametr", "Caroline" }, { "CarolineMaleNametr", "Carl" }, { "CarolineFemaleNamezh", "卡洛琳" }, { "CarolineMaleNamezh", "卡尔" },
            { "ClaireFemaleNamede", "Claire" }, { "ClaireMaleNamede", "Clark" }, { "ClaireFemaleNameen", "Claire" }, { "ClaireMaleNameen", "Clark" }, { "ClaireFemaleNamees", "Claire" }, { "ClaireMaleNamees", "Clark" }, { "ClaireFemaleNamefr", "Claire" }, { "ClaireMaleNamefr", "Clark" }, { "ClaireFemaleNamehu", "Claire" }, { "ClaireMaleNamehu", "Clark" }, { "ClaireFemaleNameit", "Claire" }, { "ClaireMaleNameit", "Clark" }, { "ClaireFemaleNameja", "クレア" }, { "ClaireMaleNameja", "クラーク" }, { "ClaireFemaleNameko", "클레어" }, { "ClaireMaleNameko", "클라크" }, { "ClaireFemaleNamept", "Claire" }, { "ClaireMaleNamept", "Clark" }, { "ClaireFemaleNameru", "Клэр" }, { "ClaireMaleNameru", "Кларк" }, { "ClaireFemaleNametr", "Claire" }, { "ClaireMaleNametr", "Clark" }, { "ClaireFemaleNamezh", "克莱尔" }, { "ClaireMaleNamezh", "克拉克" },
            { "ClintFemaleNamede", "Cleia" }, { "ClintMaleNamede", "Clint" }, { "ClintFemaleNameen", "Cleia" }, { "ClintMaleNameen", "Clint" }, { "ClintFemaleNamees", "Cleia" }, { "ClintMaleNamees", "Clint" }, { "ClintFemaleNamefr", "Cleia" }, { "ClintMaleNamefr", "Clint" }, { "ClintFemaleNamehu", "Cleia" }, { "ClintMaleNamehu", "Clint" }, { "ClintFemaleNameit", "Cleia" }, { "ClintMaleNameit", "Clint" }, { "ClintFemaleNameja", "クレア" }, { "ClintMaleNameja", "クリント" }, { "ClintFemaleNameko", "클레아" }, { "ClintMaleNameko", "클린트" }, { "ClintFemaleNamept", "Cleia" }, { "ClintMaleNamept", "Clint" }, { "ClintFemaleNameru", "Клея" }, { "ClintMaleNameru", "Клинт" }, { "ClintFemaleNametr", "Cleia" }, { "ClintMaleNametr", "Clint" }, { "ClintFemaleNamezh", "克莱亚" }, { "ClintMaleNamezh", "克林特" },
            { "CorineFemaleNamede", "Corine" }, { "CorineMaleNamede", "Conner" }, { "CorineFemaleNameen", "Corine" }, { "CorineMaleNameen", "Conner" }, { "CorineFemaleNamees", "Corine" }, { "CorineMaleNamees", "Conner" }, { "CorineFemaleNamefr", "Corine" }, { "CorineMaleNamefr", "Conner" }, { "CorineFemaleNamehu", "Corine" }, { "CorineMaleNamehu", "Conner" }, { "CorineFemaleNameit", "Corine" }, { "CorineMaleNameit", "Conner" }, { "CorineFemaleNameja", "コリーヌ" }, { "CorineMaleNameja", "コナー" }, { "CorineFemaleNameko", "코린" }, { "CorineMaleNameko", "멍청이" }, { "CorineFemaleNamept", "Corine" }, { "CorineMaleNamept", "Conner" }, { "CorineFemaleNameru", "Корин" }, { "CorineMaleNameru", "Коннер" }, { "CorineFemaleNametr", "Corine" }, { "CorineMaleNametr", "Conner" }, { "CorineFemaleNamezh", "科琳" }, { "CorineMaleNamezh", "混蛋" },
            { "DaiaFemaleNamede", "Daia" }, { "DaiaMaleNamede", "Dante" }, { "DaiaFemaleNameen", "Daia" }, { "DaiaMaleNameen", "Dante" }, { "DaiaFemaleNamees", "Daia" }, { "DaiaMaleNamees", "Dante" }, { "DaiaFemaleNamefr", "Daia" }, { "DaiaMaleNamefr", "Dante" }, { "DaiaFemaleNamehu", "Daia" }, { "DaiaMaleNamehu", "Dante" }, { "DaiaFemaleNameit", "Daia" }, { "DaiaMaleNameit", "Dante" }, { "DaiaFemaleNameja", "ダイア" }, { "DaiaMaleNameja", "ダンテ" }, { "DaiaFemaleNameko", "다이아" }, { "DaiaMaleNameko", "단테" }, { "DaiaFemaleNamept", "Daia" }, { "DaiaMaleNamept", "Dante" }, { "DaiaFemaleNameru", "Дайя" }, { "DaiaMaleNameru", "Данте" }, { "DaiaFemaleNametr", "Daia" }, { "DaiaMaleNametr", "Dante" }, { "DaiaFemaleNamezh", "戴亚" }, { "DaiaMaleNamezh", "但丁" },
            { "DemetriusFemaleNamede", "Demetria" }, { "DemetriusMaleNamede", "Demetrius" }, { "DemetriusFemaleNameen", "Demetria" }, { "DemetriusMaleNameen", "Demetrius" }, { "DemetriusFemaleNamees", "Demetria" }, { "DemetriusMaleNamees", "Demetrius" }, { "DemetriusFemaleNamefr", "Demetria" }, { "DemetriusMaleNamefr", "Demetrius" }, { "DemetriusFemaleNamehu", "Demetria" }, { "DemetriusMaleNamehu", "Demetrius" }, { "DemetriusFemaleNameit", "Demetria" }, { "DemetriusMaleNameit", "Demetrius" }, { "DemetriusFemaleNameja", "デメトリア" }, { "DemetriusMaleNameja", "ディメトリウス" }, { "DemetriusFemaleNameko", "데메트리아" }, { "DemetriusMaleNameko", "드미트리우스" }, { "DemetriusFemaleNamept", "Demetria" }, { "DemetriusMaleNamept", "Demetrius" }, { "DemetriusFemaleNameru", "Деметрия" }, { "DemetriusMaleNameru", "Деметриус" }, { "DemetriusFemaleNametr", "Demetria" }, { "DemetriusMaleNametr", "Demetrius" }, { "DemetriusFemaleNamezh", "德梅特里娅" }, { "DemetriusMaleNamezh", "德米特里厄斯" },
            { "DustyFemaleNamede", "Dusty" }, { "DustyMaleNamede", "Dusty" }, { "DustyFemaleNameen", "Dusty" }, { "DustyMaleNameen", "Dusty" }, { "DustyFemaleNamees", "Dusty" }, { "DustyMaleNamees", "Dusty" }, { "DustyFemaleNamefr", "Dusty" }, { "DustyMaleNamefr", "Dusty" }, { "DustyFemaleNamehu", "Dusty" }, { "DustyMaleNamehu", "Dusty" }, { "DustyFemaleNameit", "Dusty" }, { "DustyMaleNameit", "Dusty" }, { "DustyFemaleNameja", "ダスティ" }, { "DustyMaleNameja", "ダスティ" }, { "DustyFemaleNameko", "먼지투성이" }, { "DustyMaleNameko", "먼지투성이" }, { "DustyFemaleNamept", "Dusty" }, { "DustyMaleNamept", "Dusty" }, { "DustyFemaleNameru", "Пыльный" }, { "DustyMaleNameru", "Пыльный" }, { "DustyFemaleNametr", "Dusty" }, { "DustyMaleNametr", "Dusty" }, { "DustyFemaleNamezh", "尘土飞扬" }, { "DustyMaleNamezh", "尘土飞扬" },
            { "DwarfFemaleNamede", "Zwerg" }, { "DwarfMaleNamede", "Zwerg" }, { "DwarfFemaleNameen", "Dwarf" }, { "DwarfMaleNameen", "Dwarf" }, { "DwarfFemaleNamees", "Enana" }, { "DwarfMaleNamees", "Enano" }, { "DwarfFemaleNamefr", "Nain" }, { "DwarfMaleNamefr", "Nain" }, { "DwarfFemaleNamehu", "Törpe" }, { "DwarfMaleNamehu", "Törpe" }, { "DwarfFemaleNameit", "Nana" }, { "DwarfMaleNameit", "Nano" }, { "DwarfFemaleNameja", "ドワーフ" }, { "DwarfMaleNameja", "ドワーフ" }, { "DwarfFemaleNameko", "난쟁이" }, { "DwarfMaleNameko", "드워프" }, { "DwarfFemaleNamept", "Dwarf" }, { "DwarfMaleNamept", "Dwarfpt" }, { "DwarfFemaleNameru", "каплик" }, { "DwarfMaleNameru", "Дварф" }, { "DwarfFemaleNametr", "Cüce" }, { "DwarfMaleNametr", "Cüce" }, { "DwarfFemaleNamezh", "矮人" }, { "DwarfMaleNamezh", "矮人" },
            { "ElliottFemaleNamede", "Elena" }, { "ElliottMaleNamede", "Elliott" }, { "ElliottFemaleNameen", "Elena" }, { "ElliottMaleNameen", "Elliott" }, { "ElliottFemaleNamees", "Elena" }, { "ElliottMaleNamees", "Elliott" }, { "ElliottFemaleNamefr", "Elena" }, { "ElliottMaleNamefr", "Elliott" }, { "ElliottFemaleNamehu", "Elena" }, { "ElliottMaleNamehu", "Elliott" }, { "ElliottFemaleNameit", "Elena" }, { "ElliottMaleNameit", "Elliott" }, { "ElliottFemaleNameja", "エレナ" }, { "ElliottMaleNameja", "エリオット" }, { "ElliottFemaleNameko", "엘레나" }, { "ElliottMaleNameko", "엘리엇" }, { "ElliottFemaleNamept", "Elena" }, { "ElliottMaleNamept", "Elliott" }, { "ElliottFemaleNameru", "Елена" }, { "ElliottMaleNameru", "Эллиот" }, { "ElliottFemaleNametr", "Elena" }, { "ElliottMaleNametr", "Elliott" }, { "ElliottFemaleNamezh", "埃琳娜" }, { "ElliottMaleNamezh", "艾利欧特" },
            { "EmilyFemaleNamede", "Emily" }, { "EmilyMaleNamede", "Emilio" }, { "EmilyFemaleNameen", "Emily" }, { "EmilyMaleNameen", "Emilio" }, { "EmilyFemaleNamees", "Emily" }, { "EmilyMaleNamees", "Emilio" }, { "EmilyFemaleNamefr", "Emily" }, { "EmilyMaleNamefr", "Emilio" }, { "EmilyFemaleNamehu", "Emily" }, { "EmilyMaleNamehu", "Emilio" }, { "EmilyFemaleNameit", "Emily" }, { "EmilyMaleNameit", "Emilio" }, { "EmilyFemaleNameja", "エミリー" }, { "EmilyMaleNameja", "エミリオ" }, { "EmilyFemaleNameko", "에밀리" }, { "EmilyMaleNameko", "에밀리오" }, { "EmilyFemaleNamept", "Emily" }, { "EmilyMaleNamept", "Emilio" }, { "EmilyFemaleNameru", "Эмили" }, { "EmilyMaleNameru", "Эмилио" }, { "EmilyFemaleNametr", "Emily" }, { "EmilyMaleNametr", "Emilio" }, { "EmilyFemaleNamezh", "艾米丽" }, { "EmilyMaleNamezh", "埃米利奥" },
            { "EvelynFemaleNamede", "Evelyn" }, { "EvelynMaleNamede", "Evan" }, { "EvelynFemaleNameen", "Evelyn" }, { "EvelynMaleNameen", "Evan" }, { "EvelynFemaleNamees", "Evelyn" }, { "EvelynMaleNamees", "Evan" }, { "EvelynFemaleNamefr", "Evelyn" }, { "EvelynMaleNamefr", "Evan" }, { "EvelynFemaleNamehu", "Evelyn" }, { "EvelynMaleNamehu", "Evan" }, { "EvelynFemaleNameit", "Evelyn" }, { "EvelynMaleNameit", "Evan" }, { "EvelynFemaleNameja", "エブリン" }, { "EvelynMaleNameja", "エヴァン" }, { "EvelynFemaleNameko", "에블린" }, { "EvelynMaleNameko", "에반" }, { "EvelynFemaleNamept", "Evelyn" }, { "EvelynMaleNamept", "Evan" }, { "EvelynFemaleNameru", "Эвелин" }, { "EvelynMaleNameru", "Эван" }, { "EvelynFemaleNametr", "Evelyn" }, { "EvelynMaleNametr", "Evan" }, { "EvelynFemaleNamezh", "艾芙琳" }, { "EvelynMaleNamezh", "埃文" },
            { "EzekielFemaleNamede", "Ezra" }, { "EzekielMaleNamede", "Ezekiel" }, { "EzekielFemaleNameen", "Ezra" }, { "EzekielMaleNameen", "Ezekiel" }, { "EzekielFemaleNamees", "Ezra" }, { "EzekielMaleNamees", "Ezekiel" }, { "EzekielFemaleNamefr", "Ezra" }, { "EzekielMaleNamefr", "Ezekiel" }, { "EzekielFemaleNamehu", "Ezra" }, { "EzekielMaleNamehu", "Ezekiel" }, { "EzekielFemaleNameit", "Ezra" }, { "EzekielMaleNameit", "Ezekiel" }, { "EzekielFemaleNameja", "エズラ" }, { "EzekielMaleNameja", "エゼキエル" }, { "EzekielFemaleNameko", "에스라" }, { "EzekielMaleNameko", "에스겔" }, { "EzekielFemaleNamept", "Ezra" }, { "EzekielMaleNamept", "Ezekiel" }, { "EzekielFemaleNameru", "Эзра" }, { "EzekielMaleNameru", "Иезекииль" }, { "EzekielFemaleNametr", "Ezra" }, { "EzekielMaleNametr", "Ezekiel" }, { "EzekielFemaleNamezh", "以斯拉" }, { "EzekielMaleNamezh", "以西结" },
            { "FayeFemaleNamede", "Faye" }, { "FayeMaleNamede", "Fabian" }, { "FayeFemaleNameen", "Faye" }, { "FayeMaleNameen", "Fabian" }, { "FayeFemaleNamees", "Faye" }, { "FayeMaleNamees", "Fabian" }, { "FayeFemaleNamefr", "Faye" }, { "FayeMaleNamefr", "Fabian" }, { "FayeFemaleNamehu", "Faye" }, { "FayeMaleNamehu", "Fabian" }, { "FayeFemaleNameit", "Faye" }, { "FayeMaleNameit", "Fabian" }, { "FayeFemaleNameja", "フェイ" }, { "FayeMaleNameja", "ファビアン" }, { "FayeFemaleNameko", "페이" }, { "FayeMaleNameko", "파비안" }, { "FayeFemaleNamept", "Faye" }, { "FayeMaleNamept", "Fabian" }, { "FayeFemaleNameru", "Фэй" }, { "FayeMaleNameru", "Фабиан" }, { "FayeFemaleNametr", "Faye" }, { "FayeMaleNametr", "Fabian" }, { "FayeFemaleNamezh", "菲伊" }, { "FayeMaleNamezh", "法比安" },
            { "FizzFemaleNamede", "Fizza" }, { "FizzMaleNamede", "Fizz" }, { "FizzFemaleNameen", "Fizza" }, { "FizzMaleNameen", "Fizz" }, { "FizzFemaleNamees", "Fizza" }, { "FizzMaleNamees", "Fizz" }, { "FizzFemaleNamefr", "Fizza" }, { "FizzMaleNamefr", "Fizz" }, { "FizzFemaleNamehu", "Fizza" }, { "FizzMaleNamehu", "Fizz" }, { "FizzFemaleNameit", "Fizza" }, { "FizzMaleNameit", "Fizz" }, { "FizzFemaleNameja", "フィッツァ" }, { "FizzMaleNameja", "フィズ" }, { "FizzFemaleNameko", "피자" }, { "FizzMaleNameko", "피즈" }, { "FizzFemaleNamept", "Fizza" }, { "FizzMaleNamept", "Fizz" }, { "FizzFemaleNameru", "Фицца" }, { "FizzMaleNameru", "Физз" }, { "FizzFemaleNametr", "Fizza" }, { "FizzMaleNametr", "Fizz" }, { "FizzFemaleNamezh", "菲扎" }, { "FizzMaleNamezh", "菲兹" },
            { "FlorFemaleNamede", "Flor" }, { "FlorMaleNamede", "Floyd" }, { "FlorFemaleNameen", "Flor" }, { "FlorMaleNameen", "Floyd" }, { "FlorFemaleNamees", "Flor" }, { "FlorMaleNamees", "Floyd" }, { "FlorFemaleNamefr", "Flor" }, { "FlorMaleNamefr", "Floyd" }, { "FlorFemaleNamehu", "Flor" }, { "FlorMaleNamehu", "Floyd" }, { "FlorFemaleNameit", "Flor" }, { "FlorMaleNameit", "Floyd" }, { "FlorFemaleNameja", "フローラ" }, { "FlorMaleNameja", "フロイド" }, { "FlorFemaleNameko", "플로르" }, { "FlorMaleNameko", "플로이드" }, { "FlorFemaleNamept", "Flor" }, { "FlorMaleNamept", "Floyd" }, { "FlorFemaleNameru", "Флор" }, { "FlorMaleNameru", "Флойд" }, { "FlorFemaleNametr", "Flor" }, { "FlorMaleNametr", "Floyd" }, { "FlorFemaleNamezh", "弗洛尔" }, { "FlorMaleNamezh", "弗洛伊德" },
            { "FreddieFemaleNamede", "Frida" }, { "FreddieMaleNamede", "Freddie" }, { "FreddieFemaleNameen", "Frida" }, { "FreddieMaleNameen", "Freddie" }, { "FreddieFemaleNamees", "Frida" }, { "FreddieMaleNamees", "Freddie" }, { "FreddieFemaleNamefr", "Frida" }, { "FreddieMaleNamefr", "Freddie" }, { "FreddieFemaleNamehu", "Frida" }, { "FreddieMaleNamehu", "Freddie" }, { "FreddieFemaleNameit", "Frida" }, { "FreddieMaleNameit", "Freddie" }, { "FreddieFemaleNameja", "フリーダ" }, { "FreddieMaleNameja", "フレディ" }, { "FreddieFemaleNameko", "프리다" }, { "FreddieMaleNameko", "프레디" }, { "FreddieFemaleNamept", "Frida" }, { "FreddieMaleNamept", "Freddie" }, { "FreddieFemaleNameru", "Фрида" }, { "FreddieMaleNameru", "Фредди" }, { "FreddieFemaleNametr", "Frida" }, { "FreddieMaleNametr", "Freddie" }, { "FreddieFemaleNamezh", "弗里达" }, { "FreddieMaleNamezh", "弗雷迪" },
            { "GeorgeFemaleNamede", "Georgina" }, { "GeorgeMaleNamede", "George" }, { "GeorgeFemaleNameen", "Georgina" }, { "GeorgeMaleNameen", "George" }, { "GeorgeFemaleNamees", "Georgina" }, { "GeorgeMaleNamees", "George" }, { "GeorgeFemaleNamefr", "Georgina" }, { "GeorgeMaleNamefr", "George" }, { "GeorgeFemaleNamehu", "Georgina" }, { "GeorgeMaleNamehu", "George" }, { "GeorgeFemaleNameit", "Georgina" }, { "GeorgeMaleNameit", "George" }, { "GeorgeFemaleNameja", "ジョージナ" }, { "GeorgeMaleNameja", "ジョージ" }, { "GeorgeFemaleNameko", "조지나" }, { "GeorgeMaleNameko", "조지" }, { "GeorgeFemaleNamept", "Georgina" }, { "GeorgeMaleNamept", "George" }, { "GeorgeFemaleNameru", "Джорджина" }, { "GeorgeMaleNameru", "Джордж" }, { "GeorgeFemaleNametr", "Georgina" }, { "GeorgeMaleNametr", "George" }, { "GeorgeFemaleNamezh", "乔治娜" }, { "GeorgeMaleNamezh", "乔治" },
            { "GilFemaleNamede", "Gilda" }, { "GilMaleNamede", "Gil" }, { "GilFemaleNameen", "Gilda" }, { "GilMaleNameen", "Gil" }, { "GilFemaleNamees", "Gilda" }, { "GilMaleNamees", "Gil" }, { "GilFemaleNamefr", "Gilda" }, { "GilMaleNamefr", "Gil" }, { "GilFemaleNamehu", "Gilda" }, { "GilMaleNamehu", "Gil" }, { "GilFemaleNameit", "Gilda" }, { "GilMaleNameit", "Gil" }, { "GilFemaleNameja", "ギルダ" }, { "GilMaleNameja", "ギル" }, { "GilFemaleNameko", "길다" }, { "GilMaleNameko", "길" }, { "GilFemaleNamept", "Gilda" }, { "GilMaleNamept", "Gil" }, { "GilFemaleNameru", "Гильда" }, { "GilMaleNameru", "Гил" }, { "GilFemaleNametr", "Gilda" }, { "GilMaleNametr", "Gil" }, { "GilFemaleNamezh", "吉尔达" }, { "GilMaleNamezh", "吉尔" },
            { "GuntherFemaleNamede", "Gunda" }, { "GuntherMaleNamede", "Gunther" }, { "GuntherFemaleNameen", "Gunda" }, { "GuntherMaleNameen", "Gunther" }, { "GuntherFemaleNamees", "Gunda" }, { "GuntherMaleNamees", "Gunther" }, { "GuntherFemaleNamefr", "Gunda" }, { "GuntherMaleNamefr", "Gunther" }, { "GuntherFemaleNamehu", "Gunda" }, { "GuntherMaleNamehu", "Gunther" }, { "GuntherFemaleNameit", "Gunda" }, { "GuntherMaleNameit", "Gunther" }, { "GuntherFemaleNameja", "グンダ" }, { "GuntherMaleNameja", "ギュンター" }, { "GuntherFemaleNameko", "군다" }, { "GuntherMaleNameko", "건터" }, { "GuntherFemaleNamept", "Gunda" }, { "GuntherMaleNamept", "Gunther" }, { "GuntherFemaleNameru", "Гунда" }, { "GuntherMaleNameru", "Гюнтер" }, { "GuntherFemaleNametr", "Gunda" }, { "GuntherMaleNametr", "Gunther" }, { "GuntherFemaleNamezh", "冈达" }, { "GuntherMaleNamezh", "冈瑟" },
            { "GusFemaleNamede", "Guta" }, { "GusMaleNamede", "Gus" }, { "GusFemaleNameen", "Guta" }, { "GusMaleNameen", "Gus" }, { "GusFemaleNamees", "Guta" }, { "GusMaleNamees", "Gus" }, { "GusFemaleNamefr", "Guta" }, { "GusMaleNamefr", "Gus" }, { "GusFemaleNamehu", "Guta" }, { "GusMaleNamehu", "Gus" }, { "GusFemaleNameit", "Guta" }, { "GusMaleNameit", "Gus" }, { "GusFemaleNameja", "グータ" }, { "GusMaleNameja", "ガス" }, { "GusFemaleNameko", "구타" }, { "GusMaleNameko", "거스" }, { "GusFemaleNamept", "Guta" }, { "GusMaleNamept", "Gus" }, { "GusFemaleNameru", "Гута" }, { "GusMaleNameru", "Гас" }, { "GusFemaleNametr", "Guta" }, { "GusMaleNametr", "Gus" }, { "GusFemaleNamezh", "古塔" }, { "GusMaleNamezh", "格斯" },
            { "HaleyFemaleNamede", "Haley" }, { "HaleyMaleNamede", "Halden" }, { "HaleyFemaleNameen", "Haley" }, { "HaleyMaleNameen", "Halden" }, { "HaleyFemaleNamees", "Haley" }, { "HaleyMaleNamees", "Halden" }, { "HaleyFemaleNamefr", "Haley" }, { "HaleyMaleNamefr", "Halden" }, { "HaleyFemaleNamehu", "Haley" }, { "HaleyMaleNamehu", "Halden" }, { "HaleyFemaleNameit", "Haley" }, { "HaleyMaleNameit", "Halden" }, { "HaleyFemaleNameja", "ヘイリー" }, { "HaleyMaleNameja", "ハルデン" }, { "HaleyFemaleNameko", "헤일리" }, { "HaleyMaleNameko", "할덴" }, { "HaleyFemaleNamept", "Haley" }, { "HaleyMaleNamept", "Halden" }, { "HaleyFemaleNameru", "Хэйли" }, { "HaleyMaleNameru", "Хальден" }, { "HaleyFemaleNametr", "Haley" }, { "HaleyMaleNametr", "Halden" }, { "HaleyFemaleNamezh", "海莉" }, { "HaleyMaleNamezh", "哈尔登" },
            { "HarveyFemaleNamede", "Harriet" }, { "HarveyMaleNamede", "Harvey" }, { "HarveyFemaleNameen", "Harriet" }, { "HarveyMaleNameen", "Harvey" }, { "HarveyFemaleNamees", "Harriet" }, { "HarveyMaleNamees", "Harvey" }, { "HarveyFemaleNamefr", "Harriet" }, { "HarveyMaleNamefr", "Harvey" }, { "HarveyFemaleNamehu", "Harriet" }, { "HarveyMaleNamehu", "Harvey" }, { "HarveyFemaleNameit", "Harriet" }, { "HarveyMaleNameit", "Harvey" }, { "HarveyFemaleNameja", "ハリエット" }, { "HarveyMaleNameja", "ハーヴィー" }, { "HarveyFemaleNameko", "해리엇" }, { "HarveyMaleNameko", "하비" }, { "HarveyFemaleNamept", "Harriet" }, { "HarveyMaleNamept", "Harvey" }, { "HarveyFemaleNameru", "Харриет" }, { "HarveyMaleNameru", "Харви" }, { "HarveyFemaleNametr", "Harriet" }, { "HarveyMaleNametr", "Harvey" }, { "HarveyFemaleNamezh", "哈丽特" }, { "HarveyMaleNamezh", "哈维" },
            { "HelenFemaleNamede", "Helen" }, { "HelenMaleNamede", "Harlen" }, { "HelenFemaleNameen", "Helen" }, { "HelenMaleNameen", "Harlen" }, { "HelenFemaleNamees", "Helen" }, { "HelenMaleNamees", "Harlen" }, { "HelenFemaleNamefr", "Helen" }, { "HelenMaleNamefr", "Harlen" }, { "HelenFemaleNamehu", "Helen" }, { "HelenMaleNamehu", "Harlen" }, { "HelenFemaleNameit", "Helen" }, { "HelenMaleNameit", "Harlen" }, { "HelenFemaleNameja", "ヘレン" }, { "HelenMaleNameja", "ハーレン" }, { "HelenFemaleNameko", "헬렌" }, { "HelenMaleNameko", "할렌" }, { "HelenFemaleNamept", "Helen" }, { "HelenMaleNamept", "Harlen" }, { "HelenFemaleNameru", "Хелен" }, { "HelenMaleNameru", "Харлен" }, { "HelenFemaleNametr", "Helen" }, { "HelenMaleNametr", "Harlen" }, { "HelenFemaleNamezh", "海伦" }, { "HelenMaleNamezh", "哈伦" },
            { "HenchmanFemaleNamede", "Gefolgsfrau" }, { "HenchmanMaleNamede", "Gefolgsmann" }, { "HenchmanFemaleNameen", "Henchwoman" }, { "HenchmanMaleNameen", "Henchman" }, { "HenchmanFemaleNamees", "Esbirra" }, { "HenchmanMaleNamees", "Esbirro" }, { "HenchmanFemaleNamefr", "Mercenaire" }, { "HenchmanMaleNamefr", "Mercenaire" }, { "HenchmanFemaleNamehu", "Szolga" }, { "HenchmanMaleNamehu", "Csatlós" }, { "HenchmanFemaleNameit", "Scagnozza" }, { "HenchmanMaleNameit", "Scagnozzo" }, { "HenchmanFemaleNameja", "部下" }, { "HenchmanMaleNameja", "部下" }, { "HenchmanFemaleNameko", "심복" }, { "HenchmanMaleNameko", "심복" }, { "HenchmanFemaleNamept", "Ajudante" }, { "HenchmanMaleNamept", "Ajudante" }, { "HenchmanFemaleNameru", "Приспешник" }, { "HenchmanMaleNameru", "Приспешник" }, { "HenchmanFemaleNametr", "Uşak" }, { "HenchmanMaleNametr", "Uşak" }, { "HenchmanFemaleNamezh", "追随者" }, { "HenchmanMaleNamezh", "追随者" },
            { "IanFemaleNamede", "Ira" }, { "IanMaleNamede", "Ian" }, { "IanFemaleNameen", "Ira" }, { "IanMaleNameen", "Ian" }, { "IanFemaleNamees", "Ira" }, { "IanMaleNamees", "Ian" }, { "IanFemaleNamefr", "Ira" }, { "IanMaleNamefr", "Ian" }, { "IanFemaleNamehu", "Ira" }, { "IanMaleNamehu", "Ian" }, { "IanFemaleNameit", "Ira" }, { "IanMaleNameit", "Ian" }, { "IanFemaleNameja", "アイラ" }, { "IanMaleNameja", "イアン" }, { "IanFemaleNameko", "이라" }, { "IanMaleNameko", "이안" }, { "IanFemaleNamept", "Ira" }, { "IanMaleNamept", "Ian" }, { "IanFemaleNameru", "Ира" }, { "IanMaleNameru", "Иан" }, { "IanFemaleNametr", "Ira" }, { "IanMaleNametr", "Ian" }, { "IanFemaleNamezh", "伊拉" }, { "IanMaleNamezh", "伊恩" },
            { "IreneFemaleNamede", "Irene" }, { "IreneMaleNamede", "Irvin" }, { "IreneFemaleNameen", "Irene" }, { "IreneMaleNameen", "Irvin" }, { "IreneFemaleNamees", "Irene" }, { "IreneMaleNamees", "Irvin" }, { "IreneFemaleNamefr", "Irene" }, { "IreneMaleNamefr", "Irvin" }, { "IreneFemaleNamehu", "Irene" }, { "IreneMaleNamehu", "Irvin" }, { "IreneFemaleNameit", "Irene" }, { "IreneMaleNameit", "Irvin" }, { "IreneFemaleNameja", "アイリーン" }, { "IreneMaleNameja", "アーヴィン" }, { "IreneFemaleNameko", "아이린" }, { "IreneMaleNameko", "어빈" }, { "IreneFemaleNamept", "Irene" }, { "IreneMaleNamept", "Irvin" }, { "IreneFemaleNameru", "Ирен" }, { "IreneMaleNameru", "Ирвин" }, { "IreneFemaleNametr", "Irene" }, { "IreneMaleNametr", "Irvin" }, { "IreneFemaleNamezh", "艾琳" }, { "IreneMaleNamezh", "欧文" },
            { "IsaacFemaleNamede", "Isabel" }, { "IsaacMaleNamede", "Isaac" }, { "IsaacFemaleNameen", "Isabel" }, { "IsaacMaleNameen", "Isaac" }, { "IsaacFemaleNamees", "Isabel" }, { "IsaacMaleNamees", "Isaac" }, { "IsaacFemaleNamefr", "Isabel" }, { "IsaacMaleNamefr", "Isaac" }, { "IsaacFemaleNamehu", "Isabel" }, { "IsaacMaleNamehu", "Isaac" }, { "IsaacFemaleNameit", "Isabel" }, { "IsaacMaleNameit", "Isaac" }, { "IsaacFemaleNameja", "エリザベス" }, { "IsaacMaleNameja", "アイザック" }, { "IsaacFemaleNameko", "엘리자베스" }, { "IsaacMaleNameko", "아이작" }, { "IsaacFemaleNamept", "Isabel" }, { "IsaacMaleNamept", "Isaac" }, { "IsaacFemaleNameru", "Елизавета" }, { "IsaacMaleNameru", "Исаак" }, { "IsaacFemaleNametr", "Isabel" }, { "IsaacMaleNametr", "Isaac" }, { "IsaacFemaleNamezh", "伊丽莎白" }, { "IsaacMaleNamezh", "以撒" },
            { "JaduFemaleNamede", "Jade" }, { "JaduMaleNamede", "Jadu" }, { "JaduFemaleNameen", "Jade" }, { "JaduMaleNameen", "Jadu" }, { "JaduFemaleNamees", "Jade" }, { "JaduMaleNamees", "Jadu" }, { "JaduFemaleNamefr", "Jade" }, { "JaduMaleNamefr", "Jadu" }, { "JaduFemaleNamehu", "Jade" }, { "JaduMaleNamehu", "Jadu" }, { "JaduFemaleNameit", "Jade" }, { "JaduMaleNameit", "Jadu" }, { "JaduFemaleNameja", "ジェイド" }, { "JaduMaleNameja", "ジャドゥ" }, { "JaduFemaleNameko", "옥" }, { "JaduMaleNameko", "자두" }, { "JaduFemaleNamept", "Jade" }, { "JaduMaleNamept", "Jadu" }, { "JaduFemaleNameru", "Нефрит" }, { "JaduMaleNameru", "Джаду" }, { "JaduFemaleNametr", "Jade" }, { "JaduMaleNametr", "Jadu" }, { "JaduFemaleNamezh", "玉" }, { "JaduMaleNamezh", "贾杜" },
            { "JasFemaleNamede", "Jas" }, { "JasMaleNamede", "Jaser" }, { "JasFemaleNameen", "Jas" }, { "JasMaleNameen", "Jaser" }, { "JasFemaleNamees", "Jas" }, { "JasMaleNamees", "Jaser" }, { "JasFemaleNamefr", "Jas" }, { "JasMaleNamefr", "Jaser" }, { "JasFemaleNamehu", "Jas" }, { "JasMaleNamehu", "Jaser" }, { "JasFemaleNameit", "Jas" }, { "JasMaleNameit", "Jaser" }, { "JasFemaleNameja", "ジャス" }, { "JasMaleNameja", "ジャサー" }, { "JasFemaleNameko", "재스" }, { "JasMaleNameko", "자서르" }, { "JasFemaleNamept", "Jas" }, { "JasMaleNamept", "Jaser" }, { "JasFemaleNameru", "Джас" }, { "JasMaleNameru", "Джейсер" }, { "JasFemaleNametr", "Jas" }, { "JasMaleNametr", "Jaser" }, { "JasFemaleNamezh", "贾斯" }, { "JasMaleNamezh", "贾瑟" },
            { "JericFemaleNamede", "Jesenia" }, { "JericMaleNamede", "Jeric" }, { "JericFemaleNameen", "Jesenia" }, { "JericMaleNameen", "Jeric" }, { "JericFemaleNamees", "Jesenia" }, { "JericMaleNamees", "Jeric" }, { "JericFemaleNamefr", "Jesenia" }, { "JericMaleNamefr", "Jeric" }, { "JericFemaleNamehu", "Jesenia" }, { "JericMaleNamehu", "Jeric" }, { "JericFemaleNameit", "Jesenia" }, { "JericMaleNameit", "Jeric" }, { "JericFemaleNameja", "秋" }, { "JericMaleNameja", "ジェリック" }, { "JericFemaleNameko", "가을" }, { "JericMaleNameko", "제릭" }, { "JericFemaleNamept", "Jesenia" }, { "JericMaleNamept", "Jeric" }, { "JericFemaleNameru", "Осень" }, { "JericMaleNameru", "Джерик" }, { "JericFemaleNametr", "Jesenia" }, { "JericMaleNametr", "Jeric" }, { "JericFemaleNamezh", "秋天" }, { "JericMaleNamezh", "杰里克" },
            { "JioFemaleNamede", "Jianna" }, { "JioMaleNamede", "Jio" }, { "JioFemaleNameen", "Jianna" }, { "JioMaleNameen", "Jio" }, { "JioFemaleNamees", "Jianna" }, { "JioMaleNamees", "Jio" }, { "JioFemaleNamefr", "Jianna" }, { "JioMaleNamefr", "Jio" }, { "JioFemaleNamehu", "Jianna" }, { "JioMaleNamehu", "Jio" }, { "JioFemaleNameit", "Jianna" }, { "JioMaleNameit", "Jio" }, { "JioFemaleNameja", "ジャンナ" }, { "JioMaleNameja", "ジオ" }, { "JioFemaleNameko", "지안나" }, { "JioMaleNameko", "지오" }, { "JioFemaleNamept", "Jianna" }, { "JioMaleNamept", "Jio" }, { "JioFemaleNameru", "Джанна" }, { "JioMaleNameru", "Джио" }, { "JioFemaleNametr", "Jianna" }, { "JioMaleNametr", "Jio" }, { "JioFemaleNamezh", "吉安娜" }, { "JioMaleNamezh", "喬" },
            { "JodiFemaleNamede", "Jodi" }, { "JodiMaleNamede", "Joe" }, { "JodiFemaleNameen", "Jodi" }, { "JodiMaleNameen", "Joe" }, { "JodiFemaleNamees", "Jodi" }, { "JodiMaleNamees", "Joe" }, { "JodiFemaleNamefr", "Jodi" }, { "JodiMaleNamefr", "Joe" }, { "JodiFemaleNamehu", "Jodi" }, { "JodiMaleNamehu", "Joe" }, { "JodiFemaleNameit", "Jodi" }, { "JodiMaleNameit", "Joe" }, { "JodiFemaleNameja", "ジョディ" }, { "JodiMaleNameja", "ジョー" }, { "JodiFemaleNameko", "조디" }, { "JodiMaleNameko", "조" }, { "JodiFemaleNamept", "Jodi" }, { "JodiMaleNamept", "Joe" }, { "JodiFemaleNameru", "Джоди" }, { "JodiMaleNameru", "Джо" }, { "JodiFemaleNametr", "Jodi" }, { "JodiMaleNametr", "Joe" }, { "JodiFemaleNamezh", "乔迪" }, { "JodiMaleNamezh", "乔" },
            { "JuneFemaleNamede", "June" }, { "JuneMaleNamede", "June" }, { "JuneFemaleNameen", "June" }, { "JuneMaleNameen", "June" }, { "JuneFemaleNamees", "June" }, { "JuneMaleNamees", "June" }, { "JuneFemaleNamefr", "June" }, { "JuneMaleNamefr", "June" }, { "JuneFemaleNamehu", "June" }, { "JuneMaleNamehu", "June" }, { "JuneFemaleNameit", "June" }, { "JuneMaleNameit", "June" }, { "JuneFemaleNameja", "六月" }, { "JuneMaleNameja", "六月" }, { "JuneFemaleNameko", "쥬운" }, { "JuneMaleNameko", "쥬운" }, { "JuneFemaleNamept", "June" }, { "JuneMaleNamept", "June" }, { "JuneFemaleNameru", "июнь" }, { "JuneMaleNameru", "июнь" }, { "JuneFemaleNametr", "June" }, { "JuneMaleNametr", "June" }, { "JuneFemaleNamezh", "六月" }, { "JuneMaleNamezh", "六月" },
            { "JolyneFemaleNamede", "Jolyne" }, { "JolyneMaleNamede", "Jaylen" }, { "JolyneFemaleNameen", "Jolyne" }, { "JolyneMaleNameen", "Jaylen" }, { "JolyneFemaleNamees", "Jolyne" }, { "JolyneMaleNamees", "Jaylen" }, { "JolyneFemaleNamefr", "Jolyne" }, { "JolyneMaleNamefr", "Jaylen" }, { "JolyneFemaleNamehu", "Jolyne" }, { "JolyneMaleNamehu", "Jaylen" }, { "JolyneFemaleNameit", "Jolyne" }, { "JolyneMaleNameit", "Jaylen" }, { "JolyneFemaleNameja", "ジョリーン" }, { "JolyneMaleNameja", "ジェイレン" }, { "JolyneFemaleNameko", "졸린" }, { "JolyneMaleNameko", "제이렌" }, { "JolyneFemaleNamept", "Jolyne" }, { "JolyneMaleNamept", "Jaylen" }, { "JolyneFemaleNameru", "Джолин" }, { "JolyneMaleNameru", "Джейлен" }, { "JolyneFemaleNametr", "Jolyne" }, { "JolyneMaleNametr", "Jaylen" }, { "JolyneFemaleNamezh", "乔琳" }, { "JolyneMaleNamezh", "杰伦" },
            { "KeahiFemaleNamede", "Kehlani" }, { "KeahiMaleNamede", "Keahi" }, { "KeahiFemaleNameen", "Kehlani" }, { "KeahiMaleNameen", "Keahi" }, { "KeahiFemaleNamees", "Kehlani" }, { "KeahiMaleNamees", "Keahi" }, { "KeahiFemaleNamefr", "Kehlani" }, { "KeahiMaleNamefr", "Keahi" }, { "KeahiFemaleNamehu", "Kehlani" }, { "KeahiMaleNamehu", "Keahi" }, { "KeahiFemaleNameit", "Kehlani" }, { "KeahiMaleNameit", "Keahi" }, { "KeahiFemaleNameja", "殺人者" }, { "KeahiMaleNameja", "ケアヒ" }, { "KeahiFemaleNameko", "살인자" }, { "KeahiMaleNameko", "케아히" }, { "KeahiFemaleNamept", "Kehlani" }, { "KeahiMaleNamept", "Keahi" }, { "KeahiFemaleNameru", "Убийца" }, { "KeahiMaleNameru", "Кеахи" }, { "KeahiFemaleNametr", "Kehlani" }, { "KeahiMaleNametr", "Keahi" }, { "KeahiFemaleNamezh", "凶手" }, { "KeahiMaleNamezh", "凯阿希" },
            { "KennethFemaleNamede", "Kendall" }, { "KennethMaleNamede", "Kenneth" }, { "KennethFemaleNameen", "Kendall" }, { "KennethMaleNameen", "Kenneth" }, { "KennethFemaleNamees", "Kendall" }, { "KennethMaleNamees", "Kenneth" }, { "KennethFemaleNamefr", "Kendall" }, { "KennethMaleNamefr", "Kenneth" }, { "KennethFemaleNamehu", "Kendall" }, { "KennethMaleNamehu", "Kenneth" }, { "KennethFemaleNameit", "Kendall" }, { "KennethMaleNameit", "Kenneth" }, { "KennethFemaleNameja", "ケンドール" }, { "KennethMaleNameja", "ケネス" }, { "KennethFemaleNameko", "켄달" }, { "KennethMaleNameko", "케네스" }, { "KennethFemaleNamept", "Kendall" }, { "KennethMaleNamept", "Kenneth" }, { "KennethFemaleNameru", "Кендалл" }, { "KennethMaleNameru", "Кеннет" }, { "KennethFemaleNametr", "Kendall" }, { "KennethMaleNametr", "Kenneth" }, { "KennethFemaleNamezh", "肯德尔" }, { "KennethMaleNamezh", "肯尼思" },
            { "KentFemaleNamede", "Kenda" }, { "KentMaleNamede", "Kent" }, { "KentFemaleNameen", "Kenda" }, { "KentMaleNameen", "Kent" }, { "KentFemaleNamees", "Kenda" }, { "KentMaleNamees", "Kent" }, { "KentFemaleNamefr", "Kenda" }, { "KentMaleNamefr", "Kent" }, { "KentFemaleNamehu", "Kenda" }, { "KentMaleNamehu", "Kent" }, { "KentFemaleNameit", "Kenda" }, { "KentMaleNameit", "Kent" }, { "KentFemaleNameja", "ケンダ" }, { "KentMaleNameja", "ケント" }, { "KentFemaleNameko", "켄다" }, { "KentMaleNameko", "켄트" }, { "KentFemaleNamept", "Kenda" }, { "KentMaleNamept", "Kent" }, { "KentFemaleNameru", "Кенда" }, { "KentMaleNameru", "Кент" }, { "KentFemaleNametr", "Kenda" }, { "KentMaleNametr", "Kent" }, { "KentFemaleNamezh", "建大" }, { "KentMaleNamezh", "肯特" },
            { "KiarraFemaleNamede", "Kiarra" }, { "KiarraMaleNamede", "Kilian" }, { "KiarraFemaleNameen", "Kiarra" }, { "KiarraMaleNameen", "Kilian" }, { "KiarraFemaleNamees", "Kiarra" }, { "KiarraMaleNamees", "Kilian" }, { "KiarraFemaleNamefr", "Kiarra" }, { "KiarraMaleNamefr", "Kilian" }, { "KiarraFemaleNamehu", "Kiarra" }, { "KiarraMaleNamehu", "Kilian" }, { "KiarraFemaleNameit", "Kiarra" }, { "KiarraMaleNameit", "Kilian" }, { "KiarraFemaleNameja", "キアラ" }, { "KiarraMaleNameja", "キリアン" }, { "KiarraFemaleNameko", "키아라" }, { "KiarraMaleNameko", "킬리안" }, { "KiarraFemaleNamept", "Kiarra" }, { "KiarraMaleNamept", "Kilian" }, { "KiarraFemaleNameru", "Киарра" }, { "KiarraMaleNameru", "Килиан" }, { "KiarraFemaleNametr", "Kiarra" }, { "KiarraMaleNametr", "Kilian" }, { "KiarraFemaleNamezh", "基亚拉" }, { "KiarraMaleNamezh", "基利安" },
            { "KimpoiFemaleNamede", "Kimora" }, { "KimpoiMaleNamede", "Kimpoi" }, { "KimpoiFemaleNameen", "Kimora" }, { "KimpoiMaleNameen", "Kimpoi" }, { "KimpoiFemaleNamees", "Kimora" }, { "KimpoiMaleNamees", "Kimpoi" }, { "KimpoiFemaleNamefr", "Kimora" }, { "KimpoiMaleNamefr", "Kimpoi" }, { "KimpoiFemaleNamehu", "Kimora" }, { "KimpoiMaleNamehu", "Kimpoi" }, { "KimpoiFemaleNameit", "Kimora" }, { "KimpoiMaleNameit", "Kimpoi" }, { "KimpoiFemaleNameja", "キモーラ" }, { "KimpoiMaleNameja", "キムポイ" }, { "KimpoiFemaleNameko", "키모라" }, { "KimpoiMaleNameko", "김포이" }, { "KimpoiFemaleNamept", "Kimora" }, { "KimpoiMaleNamept", "Kimpoi" }, { "KimpoiFemaleNameru", "Кимора" }, { "KimpoiMaleNameru", "Кимпои" }, { "KimpoiFemaleNametr", "Kimora" }, { "KimpoiMaleNametr", "Kimpoi" }, { "KimpoiFemaleNamezh", "金莫拉" }, { "KimpoiMaleNamezh", "金宝" },
            { "KiwiFemaleNamede", "Kiwi" }, { "KiwiMaleNamede", "Kiwi" }, { "KiwiFemaleNameen", "Kiwi" }, { "KiwiMaleNameen", "Kiwi" }, { "KiwiFemaleNamees", "Kiwi" }, { "KiwiMaleNamees", "Kiwi" }, { "KiwiFemaleNamefr", "Kiwi" }, { "KiwiMaleNamefr", "Kiwi" }, { "KiwiFemaleNamehu", "Kiwi" }, { "KiwiMaleNamehu", "Kiwi" }, { "KiwiFemaleNameit", "Kiwi" }, { "KiwiMaleNameit", "Kiwi" }, { "KiwiFemaleNameja", "キウイ" }, { "KiwiMaleNameja", "キウイ" }, { "KiwiFemaleNameko", "키위" }, { "KiwiMaleNameko", "키위" }, { "KiwiFemaleNamept", "Kiwi" }, { "KiwiMaleNamept", "Kiwi" }, { "KiwiFemaleNameru", "киви" }, { "KiwiMaleNameru", "киви" }, { "KiwiFemaleNametr", "Kivi" }, { "KiwiMaleNametr", "Kivi" }, { "KiwiFemaleNamezh", "奇異果" }, { "KiwiMaleNamezh", "奇異果" },
            { "KrobusFemaleNamede", "Ksena" }, { "KrobusMaleNamede", "Krobus" }, { "KrobusFemaleNameen", "Ksena" }, { "KrobusMaleNameen", "Krobus" }, { "KrobusFemaleNamees", "Ksena" }, { "KrobusMaleNamees", "Krobus" }, { "KrobusFemaleNamefr", "Ksena" }, { "KrobusMaleNamefr", "Krobus" }, { "KrobusFemaleNamehu", "Ksena" }, { "KrobusMaleNamehu", "Krobus" }, { "KrobusFemaleNameit", "Ksena" }, { "KrobusMaleNameit", "Krobus" }, { "KrobusFemaleNameja", "クセナ" }, { "KrobusMaleNameja", "クロバス" }, { "KrobusFemaleNameko", "크세나" }, { "KrobusMaleNameko", "크로버스" }, { "KrobusFemaleNamept", "Ksena" }, { "KrobusMaleNamept", "Krobus" }, { "KrobusFemaleNameru", "Ксена" }, { "KrobusMaleNameru", "Кробус" }, { "KrobusFemaleNametr", "Ksena" }, { "KrobusMaleNametr", "Krobus" }, { "KrobusFemaleNamezh", "克塞娜" }, { "KrobusMaleNamezh", "科罗布斯" },
            { "LanceFemaleNamede", "Laila" }, { "LanceMaleNamede", "Lance" }, { "LanceFemaleNameen", "Laila" }, { "LanceMaleNameen", "Lance" }, { "LanceFemaleNamees", "Laila" }, { "LanceMaleNamees", "Lance" }, { "LanceFemaleNamefr", "Laila" }, { "LanceMaleNamefr", "Lance" }, { "LanceFemaleNamehu", "Laila" }, { "LanceMaleNamehu", "Lance" }, { "LanceFemaleNameit", "Laila" }, { "LanceMaleNameit", "Lance" }, { "LanceFemaleNameja", "ライラ" }, { "LanceMaleNameja", "ランス" }, { "LanceFemaleNameko", "라일라" }, { "LanceMaleNameko", "랜스" }, { "LanceFemaleNamept", "Laila" }, { "LanceMaleNamept", "Lance" }, { "LanceFemaleNameru", "Лайла" }, { "LanceMaleNameru", "Лэнс" }, { "LanceFemaleNametr", "Laila" }, { "LanceMaleNametr", "Lance" }, { "LanceFemaleNamezh", "莱拉" }, { "LanceMaleNamezh", "兰斯" },
            { "LeahFemaleNamede", "Leah" }, { "LeahMaleNamede", "Leal" }, { "LeahFemaleNameen", "Leah" }, { "LeahMaleNameen", "Leal" }, { "LeahFemaleNamees", "Leah" }, { "LeahMaleNamees", "Leal" }, { "LeahFemaleNamefr", "Leah" }, { "LeahMaleNamefr", "Leal" }, { "LeahFemaleNamehu", "Leah" }, { "LeahMaleNamehu", "Leal" }, { "LeahFemaleNameit", "Leah" }, { "LeahMaleNameit", "Leal" }, { "LeahFemaleNameja", "リア" }, { "LeahMaleNameja", "リーアル" }, { "LeahFemaleNameko", "레아" }, { "LeahMaleNameko", "리알" }, { "LeahFemaleNamept", "Leah" }, { "LeahMaleNamept", "Leal" }, { "LeahFemaleNameru", "Лея" }, { "LeahMaleNameru", "Лиал" }, { "LeahFemaleNametr", "Leah" }, { "LeahMaleNametr", "Leal" }, { "LeahFemaleNamezh", "莉亚" }, { "LeahMaleNamezh", "利尔" },
            { "LennyFemaleNamede", "Lenny" }, { "LennyMaleNamede", "Landry" }, { "LennyFemaleNameen", "Lenny" }, { "LennyMaleNameen", "Landry" }, { "LennyFemaleNamees", "Lenny" }, { "LennyMaleNamees", "Landry" }, { "LennyFemaleNamefr", "Lenny" }, { "LennyMaleNamefr", "Landry" }, { "LennyFemaleNamehu", "Lenny" }, { "LennyMaleNamehu", "Landry" }, { "LennyFemaleNameit", "Lenny" }, { "LennyMaleNameit", "Landry" }, { "LennyFemaleNameja", "レニー" }, { "LennyMaleNameja", "ランドリー" }, { "LennyFemaleNameko", "레니" }, { "LennyMaleNameko", "랜드리" }, { "LennyFemaleNamept", "Lenny" }, { "LennyMaleNamept", "Landry" }, { "LennyFemaleNameru", "Ленни" }, { "LennyMaleNameru", "Лэндри" }, { "LennyFemaleNametr", "Lenny" }, { "LennyMaleNametr", "Landry" }, { "LennyFemaleNamezh", "伦尼" }, { "LennyMaleNamezh", "兰德里" },
            { "LeoFemaleNamede", "Leona" }, { "LeoMaleNamede", "Leo" }, { "LeoFemaleNameen", "Leona" }, { "LeoMaleNameen", "Leo" }, { "LeoFemaleNamees", "Leona" }, { "LeoMaleNamees", "Leo" }, { "LeoFemaleNamefr", "Leona" }, { "LeoMaleNamefr", "Léo" }, { "LeoFemaleNamehu", "Leona" }, { "LeoMaleNamehu", "Leo" }, { "LeoFemaleNameit", "Leona" }, { "LeoMaleNameit", "Leo" }, { "LeoFemaleNameja", "レオナ" }, { "LeoMaleNameja", "レオ" }, { "LeoFemaleNameko", "레오나" }, { "LeoMaleNameko", "레오" }, { "LeoFemaleNamept", "Leona" }, { "LeoMaleNamept", "Leo" }, { "LeoFemaleNameru", "Леона" }, { "LeoMaleNameru", "Лео" }, { "LeoFemaleNametr", "Leona" }, { "LeoMaleNametr", "Leo" }, { "LeoFemaleNamezh", "莱奥娜" }, { "LeoMaleNamezh", "雷欧" },
            { "LewisFemaleNamede", "Lewa" }, { "LewisMaleNamede", "Lewis" }, { "LewisFemaleNameen", "Lewa" }, { "LewisMaleNameen", "Lewis" }, { "LewisFemaleNamees", "Lewa" }, { "LewisMaleNamees", "Lewis" }, { "LewisFemaleNamefr", "Lewa" }, { "LewisMaleNamefr", "Lewis" }, { "LewisFemaleNamehu", "Lewa" }, { "LewisMaleNamehu", "Lewis" }, { "LewisFemaleNameit", "Lewa" }, { "LewisMaleNameit", "Lewis" }, { "LewisFemaleNameja", "レワ" }, { "LewisMaleNameja", "ルイス" }, { "LewisFemaleNameko", "레와" }, { "LewisMaleNameko", "루이스" }, { "LewisFemaleNamept", "Lewa" }, { "LewisMaleNamept", "Lewis" }, { "LewisFemaleNameru", "Лева" }, { "LewisMaleNameru", "Льюис" }, { "LewisFemaleNametr", "Lewa" }, { "LewisMaleNametr", "Lewis" }, { "LewisFemaleNamezh", "莱瓦" }, { "LewisMaleNamezh", "刘易斯" },
            { "LinusFemaleNamede", "Lina" }, { "LinusMaleNamede", "Linus" }, { "LinusFemaleNameen", "Lina" }, { "LinusMaleNameen", "Linus" }, { "LinusFemaleNamees", "Lina" }, { "LinusMaleNamees", "Linus" }, { "LinusFemaleNamefr", "Lina" }, { "LinusMaleNamefr", "Linus" }, { "LinusFemaleNamehu", "Lina" }, { "LinusMaleNamehu", "Linus" }, { "LinusFemaleNameit", "Lina" }, { "LinusMaleNameit", "Linus" }, { "LinusFemaleNameja", "リナ" }, { "LinusMaleNameja", "ライナス" }, { "LinusFemaleNameko", "리나" }, { "LinusMaleNameko", "라이너스" }, { "LinusFemaleNamept", "Lina" }, { "LinusMaleNamept", "Linus" }, { "LinusFemaleNameru", "Лина" }, { "LinusMaleNameru", "Линус" }, { "LinusFemaleNametr", "Lina" }, { "LinusMaleNametr", "Linus" }, { "LinusFemaleNamezh", "莉娜" }, { "LinusMaleNamezh", "莱纳斯" },
            { "LolaFemaleNamede", "Lola" }, { "LolaMaleNamede", "Luka" }, { "LolaFemaleNameen", "Lola" }, { "LolaMaleNameen", "Luka" }, { "LolaFemaleNamees", "Lola" }, { "LolaMaleNamees", "Luka" }, { "LolaFemaleNamefr", "Lola" }, { "LolaMaleNamefr", "Luka" }, { "LolaFemaleNamehu", "Lola" }, { "LolaMaleNamehu", "Luka" }, { "LolaFemaleNameit", "Lola" }, { "LolaMaleNameit", "Luka" }, { "LolaFemaleNameja", "ローラ" }, { "LolaMaleNameja", "ルカ" }, { "LolaFemaleNameko", "롤라" }, { "LolaMaleNameko", "루카" }, { "LolaFemaleNamept", "Lola" }, { "LolaMaleNamept", "Luka" }, { "LolaFemaleNameru", "Лола" }, { "LolaMaleNameru", "Лука" }, { "LolaFemaleNametr", "Lola" }, { "LolaMaleNametr", "Luka" }, { "LolaFemaleNamezh", "萝拉" }, { "LolaMaleNamezh", "卢卡" },
            { "LorenzoFemaleNamede", "Loretta" }, { "LorenzoMaleNamede", "Lorenzo" }, { "LorenzoFemaleNameen", "Loretta" }, { "LorenzoMaleNameen", "Lorenzo" }, { "LorenzoFemaleNamees", "Loretta" }, { "LorenzoMaleNamees", "Lorenzo" }, { "LorenzoFemaleNamefr", "Loretta" }, { "LorenzoMaleNamefr", "Lorenzo" }, { "LorenzoFemaleNamehu", "Loretta" }, { "LorenzoMaleNamehu", "Lorenzo" }, { "LorenzoFemaleNameit", "Loretta" }, { "LorenzoMaleNameit", "Lorenzo" }, { "LorenzoFemaleNameja", "ロレッタ" }, { "LorenzoMaleNameja", "ロレンツォ" }, { "LorenzoFemaleNameko", "로레타" }, { "LorenzoMaleNameko", "로렌초" }, { "LorenzoFemaleNamept", "Loretta" }, { "LorenzoMaleNamept", "Lorenzo" }, { "LorenzoFemaleNameru", "Лоретта" }, { "LorenzoMaleNameru", "Лоренцо" }, { "LorenzoFemaleNametr", "Loretta" }, { "LorenzoMaleNametr", "Lorenzo" }, { "LorenzoFemaleNamezh", "洛蕾塔" }, { "LorenzoMaleNamezh", "洛伦佐" },
            { "LouieFemaleNamede", "Louise" }, { "LouieMaleNamede", "Louie" }, { "LouieFemaleNameen", "Louise" }, { "LouieMaleNameen", "Louie" }, { "LouieFemaleNamees", "Louise" }, { "LouieMaleNamees", "Louie" }, { "LouieFemaleNamefr", "Louise" }, { "LouieMaleNamefr", "Louie" }, { "LouieFemaleNamehu", "Louise" }, { "LouieMaleNamehu", "Louie" }, { "LouieFemaleNameit", "Louise" }, { "LouieMaleNameit", "Louie" }, { "LouieFemaleNameja", "ルイーズ" }, { "LouieMaleNameja", "ルイ" }, { "LouieFemaleNameko", "루이즈" }, { "LouieMaleNameko", "루이" }, { "LouieFemaleNamept", "Louise" }, { "LouieMaleNamept", "Louie" }, { "LouieFemaleNameru", "Луиза" }, { "LouieMaleNameru", "Луи" }, { "LouieFemaleNametr", "Louise" }, { "LouieMaleNametr", "Louie" }, { "LouieFemaleNamezh", "露易丝" }, { "LouieMaleNamezh", "路易" },
            { "MaddieFemaleNamede", "Maddie" }, { "MaddieMaleNamede", "Madden" }, { "MaddieFemaleNameen", "Maddie" }, { "MaddieMaleNameen", "Madden" }, { "MaddieFemaleNamees", "Maddie" }, { "MaddieMaleNamees", "Madden" }, { "MaddieFemaleNamefr", "Maddie" }, { "MaddieMaleNamefr", "Madden" }, { "MaddieFemaleNamehu", "Maddie" }, { "MaddieMaleNamehu", "Madden" }, { "MaddieFemaleNameit", "Maddie" }, { "MaddieMaleNameit", "Madden" }, { "MaddieFemaleNameja", "マディ" }, { "MaddieMaleNameja", "マッデン" }, { "MaddieFemaleNameko", "매디" }, { "MaddieMaleNameko", "매든" }, { "MaddieFemaleNamept", "Maddie" }, { "MaddieMaleNamept", "Madden" }, { "MaddieFemaleNameru", "Мэдди" }, { "MaddieMaleNameru", "Мадден" }, { "MaddieFemaleNametr", "Maddie" }, { "MaddieMaleNametr", "Madden" }, { "MaddieFemaleNamezh", "麦迪" }, { "MaddieMaleNamezh", "麦登" },
            { "MaiveFemaleNamede", "Maive" }, { "MaiveMaleNamede", "Miles" }, { "MaiveFemaleNameen", "Maive" }, { "MaiveMaleNameen", "Miles" }, { "MaiveFemaleNamees", "Maive" }, { "MaiveMaleNamees", "Miles" }, { "MaiveFemaleNamefr", "Maive" }, { "MaiveMaleNamefr", "Miles" }, { "MaiveFemaleNamehu", "Maive" }, { "MaiveMaleNamehu", "Miles" }, { "MaiveFemaleNameit", "Maive" }, { "MaiveMaleNameit", "Miles" }, { "MaiveFemaleNameja", "メイヴ" }, { "MaiveMaleNameja", "マイルズ" }, { "MaiveFemaleNameko", "마이브" }, { "MaiveMaleNameko", "마일" }, { "MaiveFemaleNamept", "Maive" }, { "MaiveMaleNamept", "Miles" }, { "MaiveFemaleNameru", "Майв" }, { "MaiveMaleNameru", "Миль" }, { "MaiveFemaleNametr", "Maive" }, { "MaiveMaleNametr", "Miles" }, { "MaiveFemaleNamezh", "梅芙" }, { "MaiveMaleNamezh", "迈尔斯" },
            { "MalayaFemaleNamede", "Malaya" }, { "MalayaMaleNamede", "Malaki" }, { "MalayaFemaleNameen", "Malaya" }, { "MalayaMaleNameen", "Malaki" }, { "MalayaFemaleNamees", "Malaya" }, { "MalayaMaleNamees", "Malaki" }, { "MalayaFemaleNamefr", "Malaya" }, { "MalayaMaleNamefr", "Malaki" }, { "MalayaFemaleNamehu", "Malaya" }, { "MalayaMaleNamehu", "Malaki" }, { "MalayaFemaleNameit", "Malaya" }, { "MalayaMaleNameit", "Malaki" }, { "MalayaFemaleNameja", "無料" }, { "MalayaMaleNameja", "大きい" }, { "MalayaFemaleNameko", "무료" }, { "MalayaMaleNameko", "큰" }, { "MalayaFemaleNamept", "Malaya" }, { "MalayaMaleNamept", "Malaki" }, { "MalayaFemaleNameru", "Бесплатно" }, { "MalayaMaleNameru", "Большой" }, { "MalayaFemaleNametr", "Malaya" }, { "MalayaMaleNametr", "Malaki" }, { "MalayaFemaleNamezh", "免费" }, { "MalayaMaleNamezh", "大" },
            { "MarinerFemaleNamede", "Alte Seefrau" }, { "MarinerMaleNamede", "Alter Seemann" }, { "MarinerFemaleNameen", "Old Mariner" }, { "MarinerMaleNameen", "Old Mariner" }, { "MarinerFemaleNamees", "Vieja marinera" }, { "MarinerMaleNamees", "Viejo marinero" }, { "MarinerFemaleNamefr", "Vieux marinier" }, { "MarinerMaleNamefr", "Vieux marinier" }, { "MarinerFemaleNamehu", "Öreg tengerész" }, { "MarinerMaleNamehu", "Öreg tengerész" }, { "MarinerFemaleNameit", "Vecchio marinaio" }, { "MarinerMaleNameit", "Vecchio marinaio" }, { "MarinerFemaleNameja", "年老いた水夫" }, { "MarinerMaleNameja", "年老いた水夫" }, { "MarinerFemaleNameko", "늙은 선원" }, { "MarinerMaleNameko", "늙은 선원" }, { "MarinerFemaleNamept", "Velha marinheira" }, { "MarinerMaleNamept", "Velho marinheiro" }, { "MarinerFemaleNameru", "Старый мореход" }, { "MarinerMaleNameru", "Старый мореход" }, { "MarinerFemaleNametr", "Yaşlı Denizci" }, { "MarinerMaleNametr", "Yaşlı Denizci" }, { "MarinerFemaleNamezh", "老水手" }, { "MarinerMaleNamezh", "老水手" },
            { "MarlonFemaleNamede", "Marlen" }, { "MarlonMaleNamede", "Marlon" }, { "MarlonFemaleNameen", "Marlen" }, { "MarlonMaleNameen", "Marlon" }, { "MarlonFemaleNamees", "Marlen" }, { "MarlonMaleNamees", "Marlon" }, { "MarlonFemaleNamefr", "Marlen" }, { "MarlonMaleNamefr", "Marlon" }, { "MarlonFemaleNamehu", "Marlen" }, { "MarlonMaleNamehu", "Marlon" }, { "MarlonFemaleNameit", "Marlen" }, { "MarlonMaleNameit", "Marlon" }, { "MarlonFemaleNameja", "マーレン" }, { "MarlonMaleNameja", "マーロン" }, { "MarlonFemaleNameko", "마를렌" }, { "MarlonMaleNameko", "말론" }, { "MarlonFemaleNamept", "Marlen" }, { "MarlonMaleNamept", "Marlon" }, { "MarlonFemaleNameru", "Марлен" }, { "MarlonMaleNameru", "Марлон" }, { "MarlonFemaleNametr", "Marlen" }, { "MarlonMaleNametr", "Marlon" }, { "MarlonFemaleNamezh", "玛琳" }, { "MarlonMaleNamezh", "马龙" },
            { "MarnieFemaleNamede", "Marnie" }, { "MarnieMaleNamede", "Marty" }, { "MarnieFemaleNameen", "Marnie" }, { "MarnieMaleNameen", "Marty" }, { "MarnieFemaleNamees", "Marnie" }, { "MarnieMaleNamees", "Marty" }, { "MarnieFemaleNamefr", "Marnie" }, { "MarnieMaleNamefr", "Marty" }, { "MarnieFemaleNamehu", "Marnie" }, { "MarnieMaleNamehu", "Marty" }, { "MarnieFemaleNameit", "Marnie" }, { "MarnieMaleNameit", "Marty" }, { "MarnieFemaleNameja", "マーニー" }, { "MarnieMaleNameja", "マーティ" }, { "MarnieFemaleNameko", "마니" }, { "MarnieMaleNameko", "마티" }, { "MarnieFemaleNamept", "Marnie" }, { "MarnieMaleNamept", "Marty" }, { "MarnieFemaleNameru", "Марни" }, { "MarnieMaleNameru", "Марти" }, { "MarnieFemaleNametr", "Marnie" }, { "MarnieMaleNametr", "Marty" }, { "MarnieFemaleNamezh", "玛妮" }, { "MarnieMaleNamezh", "马蒂" },
            { "MartinFemaleNamede", "Martina" }, { "MartinMaleNamede", "Martin" }, { "MartinFemaleNameen", "Martina" }, { "MartinMaleNameen", "Martin" }, { "MartinFemaleNamees", "Martina" }, { "MartinMaleNamees", "Martin" }, { "MartinFemaleNamefr", "Martina" }, { "MartinMaleNamefr", "Martin" }, { "MartinFemaleNamehu", "Martina" }, { "MartinMaleNamehu", "Martin" }, { "MartinFemaleNameit", "Martina" }, { "MartinMaleNameit", "Martin" }, { "MartinFemaleNameja", "マルティナ" }, { "MartinMaleNameja", "マーティン" }, { "MartinFemaleNameko", "마르티나" }, { "MartinMaleNameko", "마틴" }, { "MartinFemaleNamept", "Martina" }, { "MartinMaleNamept", "Martin" }, { "MartinFemaleNameru", "Мартина" }, { "MartinMaleNameru", "Мартин" }, { "MartinFemaleNametr", "Martina" }, { "MartinMaleNametr", "Martin" }, { "MartinFemaleNamezh", "玛蒂娜" }, { "MartinMaleNamezh", "马丁" },
            { "MaruFemaleNamede", "Maru" }, { "MaruMaleNamede", "Marv" }, { "MaruFemaleNameen", "Maru" }, { "MaruMaleNameen", "Marv" }, { "MaruFemaleNamees", "Maru" }, { "MaruMaleNamees", "Marv" }, { "MaruFemaleNamefr", "Maru" }, { "MaruMaleNamefr", "Marv" }, { "MaruFemaleNamehu", "Maru" }, { "MaruMaleNamehu", "Marv" }, { "MaruFemaleNameit", "Maru" }, { "MaruMaleNameit", "Marv" }, { "MaruFemaleNameja", "マル" }, { "MaruMaleNameja", "マーヴ" }, { "MaruFemaleNameko", "마루" }, { "MaruMaleNameko", "마브" }, { "MaruFemaleNamept", "Maru" }, { "MaruMaleNamept", "Marv" }, { "MaruFemaleNameru", "Мару" }, { "MaruMaleNameru", "Марв" }, { "MaruFemaleNametr", "Maru" }, { "MaruMaleNametr", "Marv" }, { "MaruFemaleNamezh", "玛鲁" }, { "MaruMaleNamezh", "马夫" },
            { "MorganFemaleNamede", "Morgana" }, { "MorganMaleNamede", "Morgan" }, { "MorganFemaleNameen", "Morgana" }, { "MorganMaleNameen", "Morgan" }, { "MorganFemaleNamees", "Morgana" }, { "MorganMaleNamees", "Morgan" }, { "MorganFemaleNamefr", "Morgana" }, { "MorganMaleNamefr", "Morgan" }, { "MorganFemaleNamehu", "Morgana" }, { "MorganMaleNamehu", "Morgan" }, { "MorganFemaleNameit", "Morgana" }, { "MorganMaleNameit", "Morgan" }, { "MorganFemaleNameja", "モルガナ" }, { "MorganMaleNameja", "モーガン" }, { "MorganFemaleNameko", "모르가나" }, { "MorganMaleNameko", "모건" }, { "MorganFemaleNamept", "Morgana" }, { "MorganMaleNamept", "Morgan" }, { "MorganFemaleNameru", "Моргана" }, { "MorganMaleNameru", "Морган" }, { "MorganFemaleNametr", "Morgana" }, { "MorganMaleNametr", "Morgan" }, { "MorganFemaleNamezh", "摩根娜" }, { "MorganMaleNamezh", "摩根" },
            { "MorrisFemaleNamede", "Morrisa" }, { "MorrisMaleNamede", "Morris" }, { "MorrisFemaleNameen", "Morrisa" }, { "MorrisMaleNameen", "Morris" }, { "MorrisFemaleNamees", "Morrisa" }, { "MorrisMaleNamees", "Morris" }, { "MorrisFemaleNamefr", "Morrisa" }, { "MorrisMaleNamefr", "Morris" }, { "MorrisFemaleNamehu", "Morrisa" }, { "MorrisMaleNamehu", "Morris" }, { "MorrisFemaleNameit", "Morrisa" }, { "MorrisMaleNameit", "Morris" }, { "MorrisFemaleNameja", "モリッサ" }, { "MorrisMaleNameja", "モーリス" }, { "MorrisFemaleNameko", "모리사" }, { "MorrisMaleNameko", "모리스" }, { "MorrisFemaleNamept", "Morrisa" }, { "MorrisMaleNamept", "Morris" }, { "MorrisFemaleNameru", "Морриса" }, { "MorrisMaleNameru", "Моррис" }, { "MorrisFemaleNametr", "Morrisa" }, { "MorrisMaleNametr", "Morris" }, { "MorrisFemaleNamezh", "莫里萨" }, { "MorrisMaleNamezh", "莫里斯" },
            { "MrQiFemaleNamede", "Ms. Qi" }, { "MrQiMaleNamede", "Mr. Qi" }, { "MrQiFemaleNameen", "Ms. Qi" }, { "MrQiMaleNameen", "Mr. Qi" }, { "MrQiFemaleNamees", "Señora Qi" }, { "MrQiMaleNamees", "Señor Qi" }, { "MrQiFemaleNamefr", "Mademoiselle Qi" }, { "MrQiMaleNamefr", "Monsieur Qi" }, { "MrQiFemaleNamehu", "Ms. Qi" }, { "MrQiMaleNamehu", "Mr. Qi" }, { "MrQiFemaleNameit", "Ms. Qi" }, { "MrQiMaleNameit", "Mr. Qi" }, { "MrQiFemaleNameja", "ミセスQi" }, { "MrQiMaleNameja", "ミスターQi" }, { "MrQiFemaleNameko", "미스 치" }, { "MrQiMaleNameko", "미스터 치" }, { "MrQiFemaleNamept", "Sra. Qi" }, { "MrQiMaleNamept", "Sr. Qi" }, { "MrQiFemaleNameru", "Мисс Ки" }, { "MrQiMaleNameru", "Мистер Ки" }, { "MrQiFemaleNametr", "Bayan Qi" }, { "MrQiMaleNametr", "Bay Qi" }, { "MrQiFemaleNamezh", "齐小姐" }, { "MrQiMaleNamezh", "齐小姐" },
            { "NaomiFemaleNamede", "Naomi" }, { "NaomiMaleNamede", "Naim" }, { "NaomiFemaleNameen", "Naomi" }, { "NaomiMaleNameen", "Naim" }, { "NaomiFemaleNamees", "Naomi" }, { "NaomiMaleNamees", "Naim" }, { "NaomiFemaleNamefr", "Naomi" }, { "NaomiMaleNamefr", "Naim" }, { "NaomiFemaleNamehu", "Naomi" }, { "NaomiMaleNamehu", "Naim" }, { "NaomiFemaleNameit", "Naomi" }, { "NaomiMaleNameit", "Naim" }, { "NaomiFemaleNameja", "ナオミ" }, { "NaomiMaleNameja", "ナイム" }, { "NaomiFemaleNameko", "나오미" }, { "NaomiMaleNameko", "나임" }, { "NaomiFemaleNamept", "Naomi" }, { "NaomiMaleNamept", "Naim" }, { "NaomiFemaleNameru", "Наоми" }, { "NaomiMaleNameru", "Наим" }, { "NaomiFemaleNametr", "Naomi" }, { "NaomiMaleNametr", "Naim" }, { "NaomiFemaleNamezh", "娜奥米" }, { "NaomiMaleNamezh", "奈姆" },
            { "OlgaFemaleNamede", "Olga" }, { "OlgaMaleNamede", "Olan" }, { "OlgaFemaleNameen", "Olga" }, { "OlgaMaleNameen", "Olan" }, { "OlgaFemaleNamees", "Olga" }, { "OlgaMaleNamees", "Olan" }, { "OlgaFemaleNamefr", "Olga" }, { "OlgaMaleNamefr", "Olan" }, { "OlgaFemaleNamehu", "Olga" }, { "OlgaMaleNamehu", "Olan" }, { "OlgaFemaleNameit", "Olga" }, { "OlgaMaleNameit", "Olan" }, { "OlgaFemaleNameja", "オルガ" }, { "OlgaMaleNameja", "オラン" }, { "OlgaFemaleNameko", "올가" }, { "OlgaMaleNameko", "올란" }, { "OlgaFemaleNamept", "Olga" }, { "OlgaMaleNamept", "Olan" }, { "OlgaFemaleNameru", "Ольга" }, { "OlgaMaleNameru", "Олан" }, { "OlgaFemaleNametr", "Olga" }, { "OlgaMaleNametr", "Olan" }, { "OlgaFemaleNamezh", "奥尔加" }, { "OlgaMaleNamezh", "奥兰" },
            { "OliviaFemaleNamede", "Olivia" }, { "OliviaMaleNamede", "Olivier" }, { "OliviaFemaleNameen", "Olivia" }, { "OliviaMaleNameen", "Olivier" }, { "OliviaFemaleNamees", "Olivia" }, { "OliviaMaleNamees", "Olivier" }, { "OliviaFemaleNamefr", "Olivia" }, { "OliviaMaleNamefr", "Olivier" }, { "OliviaFemaleNamehu", "Olivia" }, { "OliviaMaleNamehu", "Olivier" }, { "OliviaFemaleNameit", "Olivia" }, { "OliviaMaleNameit", "Olivier" }, { "OliviaFemaleNameja", "オリビア" }, { "OliviaMaleNameja", "オリヴィエ" }, { "OliviaFemaleNameko", "올리비아" }, { "OliviaMaleNameko", "올리비에" }, { "OliviaFemaleNamept", "Olivia" }, { "OliviaMaleNamept", "Olivier" }, { "OliviaFemaleNameru", "Оливия" }, { "OliviaMaleNameru", "Оливье" }, { "OliviaFemaleNametr", "Olivia" }, { "OliviaMaleNametr", "Olivier" }, { "OliviaFemaleNamezh", "奥利维亚" }, { "OliviaMaleNamezh", "橄榄树" },
            { "PaulaFemaleNamede", "Paula" }, { "PaulaMaleNamede", "Pablo" }, { "PaulaFemaleNameen", "Paula" }, { "PaulaMaleNameen", "Pablo" }, { "PaulaFemaleNamees", "Paula" }, { "PaulaMaleNamees", "Pablo" }, { "PaulaFemaleNamefr", "Paula" }, { "PaulaMaleNamefr", "Pablo" }, { "PaulaFemaleNamehu", "Paula" }, { "PaulaMaleNamehu", "Pablo" }, { "PaulaFemaleNameit", "Paula" }, { "PaulaMaleNameit", "Pablo" }, { "PaulaFemaleNameja", "ポーラ" }, { "PaulaMaleNameja", "パブロ" }, { "PaulaFemaleNameko", "폴라" }, { "PaulaMaleNameko", "파블로" }, { "PaulaFemaleNamept", "Paula" }, { "PaulaMaleNamept", "Pablo" }, { "PaulaFemaleNameru", "Паула" }, { "PaulaMaleNameru", "Пабло" }, { "PaulaFemaleNametr", "Paula" }, { "PaulaMaleNametr", "Pablo" }, { "PaulaFemaleNamezh", "宝拉" }, { "PaulaMaleNamezh", "巴勃罗" },
            { "PamFemaleNamede", "Pam" }, { "PamMaleNamede", "Palmer" }, { "PamFemaleNameen", "Pam" }, { "PamMaleNameen", "Palmer" }, { "PamFemaleNamees", "Pam" }, { "PamMaleNamees", "Palmer" }, { "PamFemaleNamefr", "Pam" }, { "PamMaleNamefr", "Palmer" }, { "PamFemaleNamehu", "Pam" }, { "PamMaleNamehu", "Palmer" }, { "PamFemaleNameit", "Pam" }, { "PamMaleNameit", "Palmer" }, { "PamFemaleNameja", "パム" }, { "PamMaleNameja", "ヤシの木" }, { "PamFemaleNameko", "팸" }, { "PamMaleNameko", "야자수" }, { "PamFemaleNamept", "Pam" }, { "PamMaleNamept", "Palmer" }, { "PamFemaleNameru", "Пэм" }, { "PamMaleNameru", "Пальмы" }, { "PamFemaleNametr", "Pam" }, { "PamMaleNametr", "Palmer" }, { "PamFemaleNamezh", "潘姆" }, { "PamMaleNamezh", "棕榈树" },
            { "PeachesFemaleNamede", "Pfirsiche" }, { "PeachesMaleNamede", "Pfirsiche" }, { "PeachesFemaleNameen", "Peaches" }, { "PeachesMaleNameen", "Peaches" }, { "PeachesFemaleNamees", "Melocotones" }, { "PeachesMaleNamees", "Melocotones" }, { "PeachesFemaleNamefr", "Pêches" }, { "PeachesMaleNamefr", "Pêches" }, { "PeachesFemaleNamehu", "Őszibarack" }, { "PeachesMaleNamehu", "Őszibarack" }, { "PeachesFemaleNameit", "Pesche" }, { "PeachesMaleNameit", "Pesche" }, { "PeachesFemaleNameja", "桃" }, { "PeachesMaleNameja", "桃" }, { "PeachesFemaleNameko", "복숭아" }, { "PeachesMaleNameko", "복숭아" }, { "PeachesFemaleNamept", "Pêssegos" }, { "PeachesMaleNamept", "Pêssegos" }, { "PeachesFemaleNameru", "Персики" }, { "PeachesMaleNameru", "Персики" }, { "PeachesFemaleNametr", "Şeftaliler" }, { "PeachesMaleNametr", "Şeftaliler" }, { "PeachesFemaleNamezh", "桃子" }, { "PeachesMaleNamezh", "桃子" },
            { "PennyFemaleNamede", "Penny" }, { "PennyMaleNamede", "Penn" }, { "PennyFemaleNameen", "Penny" }, { "PennyMaleNameen", "Penn" }, { "PennyFemaleNamees", "Penny" }, { "PennyMaleNamees", "Penn" }, { "PennyFemaleNamefr", "Penny" }, { "PennyMaleNamefr", "Penn" }, { "PennyFemaleNamehu", "Penny" }, { "PennyMaleNamehu", "Penn" }, { "PennyFemaleNameit", "Penny" }, { "PennyMaleNameit", "Penn" }, { "PennyFemaleNameja", "ペニー" }, { "PennyMaleNameja", "ペン" }, { "PennyFemaleNameko", "페니" }, { "PennyMaleNameko", "펜" }, { "PennyFemaleNamept", "Penny" }, { "PennyMaleNamept", "Penn" }, { "PennyFemaleNameru", "Пенни" }, { "PennyMaleNameru", "Пенн" }, { "PennyFemaleNametr", "Penny" }, { "PennyMaleNametr", "Penn" }, { "PennyFemaleNamezh", "潘妮" }, { "PennyMaleNamezh", "宾夕法尼亚" },
            { "PhilipFemaleNamede", "Philippa" }, { "PhilipMaleNamede", "Philip" }, { "PhilipFemaleNameen", "Philippa" }, { "PhilipMaleNameen", "Philip" }, { "PhilipFemaleNamees", "Philippa" }, { "PhilipMaleNamees", "Philip" }, { "PhilipFemaleNamefr", "Philippa" }, { "PhilipMaleNamefr", "Philip" }, { "PhilipFemaleNamehu", "Philippa" }, { "PhilipMaleNamehu", "Philip" }, { "PhilipFemaleNameit", "Philippa" }, { "PhilipMaleNameit", "Philip" }, { "PhilipFemaleNameja", "フィリッパ" }, { "PhilipMaleNameja", "フィリップ" }, { "PhilipFemaleNameko", "필리파" }, { "PhilipMaleNameko", "필립" }, { "PhilipFemaleNamept", "Philippa" }, { "PhilipMaleNamept", "Philip" }, { "PhilipFemaleNameru", "Филиппа" }, { "PhilipMaleNameru", "Филипп" }, { "PhilipFemaleNametr", "Philippa" }, { "PhilipMaleNametr", "Philip" }, { "PhilipFemaleNamezh", "菲利帕" }, { "PhilipMaleNamezh", "菲利普" },
            { "PierreFemaleNamede", "Piera" }, { "PierreMaleNamede", "Pierre" }, { "PierreFemaleNameen", "Piera" }, { "PierreMaleNameen", "Pierre" }, { "PierreFemaleNamees", "Piera" }, { "PierreMaleNamees", "Pierre" }, { "PierreFemaleNamefr", "Piera" }, { "PierreMaleNamefr", "Pierre" }, { "PierreFemaleNamehu", "Piera" }, { "PierreMaleNamehu", "Pierre" }, { "PierreFemaleNameit", "Piera" }, { "PierreMaleNameit", "Pierre" }, { "PierreFemaleNameja", "ピエラ" }, { "PierreMaleNameja", "ピエール" }, { "PierreFemaleNameko", "피에라" }, { "PierreMaleNameko", "피에르" }, { "PierreFemaleNamept", "Piera" }, { "PierreMaleNamept", "Pierre" }, { "PierreFemaleNameru", "Пьера" }, { "PierreMaleNameru", "Пьер" }, { "PierreFemaleNametr", "Piera" }, { "PierreMaleNametr", "Pierre" }, { "PierreFemaleNamezh", "皮耶拉" }, { "PierreMaleNamezh", "皮埃尔" },
            { "PikaFemaleNamede", "Pia" }, { "PikaMaleNamede", "Pika" }, { "PikaFemaleNameen", "Pia" }, { "PikaMaleNameen", "Pika" }, { "PikaFemaleNamees", "Pia" }, { "PikaMaleNamees", "Pika" }, { "PikaFemaleNamefr", "Pia" }, { "PikaMaleNamefr", "Pika" }, { "PikaFemaleNamehu", "Pia" }, { "PikaMaleNamehu", "Pika" }, { "PikaFemaleNameit", "Pia" }, { "PikaMaleNameit", "Pika" }, { "PikaFemaleNameja", "ピア" }, { "PikaMaleNameja", "ピカ" }, { "PikaFemaleNameko", "피아" }, { "PikaMaleNameko", "피카" }, { "PikaFemaleNamept", "Pia" }, { "PikaMaleNamept", "Pika" }, { "PikaFemaleNameru", "Пиа" }, { "PikaMaleNameru", "Пика" }, { "PikaFemaleNametr", "Pia" }, { "PikaMaleNametr", "Pika" }, { "PikaFemaleNamezh", "皮娅" }, { "PikaMaleNamezh", "皮卡" },
            { "PipoFemaleNamede", "Piper" }, { "PipoMaleNamede", "Pipo" }, { "PipoFemaleNameen", "Piper" }, { "PipoMaleNameen", "Pipo" }, { "PipoFemaleNamees", "Piper" }, { "PipoMaleNamees", "Pipo" }, { "PipoFemaleNamefr", "Piper" }, { "PipoMaleNamefr", "Pipo" }, { "PipoFemaleNamehu", "Piper" }, { "PipoMaleNamehu", "Pipo" }, { "PipoFemaleNameit", "Piper" }, { "PipoMaleNameit", "Pipo" }, { "PipoFemaleNameja", "パイパー" }, { "PipoMaleNameja", "ピポ" }, { "PipoFemaleNameko", "파이퍼" }, { "PipoMaleNameko", "피포" }, { "PipoFemaleNamept", "Piper" }, { "PipoMaleNamept", "Pipo" }, { "PipoFemaleNameru", "Пайпер" }, { "PipoMaleNameru", "Пипо" }, { "PipoFemaleNametr", "Piper" }, { "PipoMaleNametr", "Pipo" }, { "PipoFemaleNamezh", "派珀" }, { "PipoMaleNamezh", "皮波" },
            { "RaeriyalaFemaleNamede", "Raeriyala" }, { "RaeriyalaMaleNamede", "Raylan" }, { "RaeriyalaFemaleNameen", "Raeriyala" }, { "RaeriyalaMaleNameen", "Raylan" }, { "RaeriyalaFemaleNamees", "Raeriyala" }, { "RaeriyalaMaleNamees", "Raylan" }, { "RaeriyalaFemaleNamefr", "Raeriyala" }, { "RaeriyalaMaleNamefr", "Raylan" }, { "RaeriyalaFemaleNamehu", "Raeriyala" }, { "RaeriyalaMaleNamehu", "Raylan" }, { "RaeriyalaFemaleNameit", "Raeriyala" }, { "RaeriyalaMaleNameit", "Raylan" }, { "RaeriyalaFemaleNameja", "レア" }, { "RaeriyalaMaleNameja", "レイラン" }, { "RaeriyalaFemaleNameko", "희귀한" }, { "RaeriyalaMaleNameko", "레이런" }, { "RaeriyalaFemaleNamept", "Raeriyala" }, { "RaeriyalaMaleNamept", "Raylan" }, { "RaeriyalaFemaleNameru", "Редкий" }, { "RaeriyalaMaleNameru", "Рэйлан" }, { "RaeriyalaFemaleNametr", "Raeriyala" }, { "RaeriyalaMaleNametr", "Raylan" }, { "RaeriyalaFemaleNamezh", "稀有" }, { "RaeriyalaMaleNamezh", "雷兰" },
            { "RazolynNamede", "Razolyn" }, { "RazolynNameen", "Razolyn" }, { "RazolynNamees", "Razolyn" }, { "RazolynNamefr", "Razolyn" }, { "RazolynNamehu", "Razolyn" }, { "RazolynNameit", "Razolyn" }, { "RazolynNameja", "カミソリの刃" }, { "RazolynNameko", "면도날" }, { "RazolynNamept", "Razolyn" }, { "RazolynNameru", "Лезвие бритвы" }, { "RazolynNametr", "Razolyn" }, { "RazolynNamezh", "剃须刀片" },
            { "RichardFemaleNamede", "Rachel" }, { "RichardMaleNamede", "Richard" }, { "RichardFemaleNameen", "Rachel" }, { "RichardMaleNameen", "Richard" }, { "RichardFemaleNamees", "Rachel" }, { "RichardMaleNamees", "Richard" }, { "RichardFemaleNamefr", "Rachel" }, { "RichardMaleNamefr", "Richard" }, { "RichardFemaleNamehu", "Rachel" }, { "RichardMaleNamehu", "Richard" }, { "RichardFemaleNameit", "Rachel" }, { "RichardMaleNameit", "Richard" }, { "RichardFemaleNameja", "レイチェル" }, { "RichardMaleNameja", "リチャード" }, { "RichardFemaleNameko", "레이첼" }, { "RichardMaleNameko", "리처드" }, { "RichardFemaleNamept", "Rachel" }, { "RichardMaleNamept", "Richard" }, { "RichardFemaleNameru", "Рэйчел" }, { "RichardMaleNameru", "Ричард" }, { "RichardFemaleNametr", "Rachel" }, { "RichardMaleNametr", "Richard" }, { "RichardFemaleNamezh", "瑞秋" }, { "RichardMaleNamezh", "理查德" },
            { "RobinFemaleNamede", "Robin" }, { "RobinMaleNamede", "Robert" }, { "RobinFemaleNameen", "Robin" }, { "RobinMaleNameen", "Robert" }, { "RobinFemaleNamees", "Robin" }, { "RobinMaleNamees", "Robert" }, { "RobinFemaleNamefr", "Robine" }, { "RobinMaleNamefr", "Robert" }, { "RobinFemaleNamehu", "Robin" }, { "RobinMaleNamehu", "Robert" }, { "RobinFemaleNameit", "Robin" }, { "RobinMaleNameit", "Robert" }, { "RobinFemaleNameja", "ロビン" }, { "RobinMaleNameja", "ロバート" }, { "RobinFemaleNameko", "로빈" }, { "RobinMaleNameko", "로버트" }, { "RobinFemaleNamept", "Robin" }, { "RobinMaleNamept", "Robert" }, { "RobinFemaleNameru", "Робин" }, { "RobinMaleNameru", "Роберт" }, { "RobinFemaleNametr", "Robin" }, { "RobinMaleNametr", "Robert" }, { "RobinFemaleNamezh", "罗宾" }, { "RobinMaleNamezh", "罗伯特" },
            { "SamFemaleNamede", "Sam" }, { "SamMaleNamede", "Sam" }, { "SamFemaleNameen", "Sam" }, { "SamMaleNameen", "Sam" }, { "SamFemaleNamees", "Sam" }, { "SamMaleNamees", "Sam" }, { "SamFemaleNamefr", "Sam" }, { "SamMaleNamefr", "Sam" }, { "SamFemaleNamehu", "Sam" }, { "SamMaleNamehu", "Sam" }, { "SamFemaleNameit", "Sam" }, { "SamMaleNameit", "Sam" }, { "SamFemaleNameja", "サム" }, { "SamMaleNameja", "サム" }, { "SamFemaleNameko", "샘" }, { "SamMaleNameko", "샘" }, { "SamFemaleNamept", "Sam" }, { "SamMaleNamept", "Sam" }, { "SamFemaleNameru", "Сэм" }, { "SamMaleNameru", "Сэм" }, { "SamFemaleNametr", "Sam" }, { "SamMaleNametr", "Sam" }, { "SamFemaleNamezh", "萨姆" }, { "SamMaleNamezh", "山姆" },
            { "SamFemaleLongnamede", "Samantha" }, { "SamMaleLongnamede", "Samson" }, { "SamFemaleLongnameen", "Samantha" }, { "SamMaleLongnameen", "Samson" }, { "SamFemaleLongnamees", "Samantha" }, { "SamMaleLongnamees", "Samson" }, { "SamFemaleLongnamefr", "Samantha" }, { "SamMaleLongnamefr", "Samson" }, { "SamFemaleLongnamehu", "Samantha" }, { "SamMaleLongnamehu", "Samson" }, { "SamFemaleLongnameit", "Samantha" }, { "SamMaleLongnameit", "Samson" }, { "SamFemaleLongnameja", "サマンサ" }, { "SamMaleLongnameja", "サムソン" }, { "SamFemaleLongnameko", "사만다" }, { "SamMaleLongnameko", "삼손" }, { "SamFemaleLongnamept", "Samantha" }, { "SamMaleLongnamept", "Samson" }, { "SamFemaleLongnameru", "Саманта" }, { "SamMaleLongnameru", "Самсон" }, { "SamFemaleLongnametr", "Samantha" }, { "SamMaleLongnametr", "Samson" }, { "SamFemaleLongnamezh", "萨姆莎" }, { "SamMaleLongnamezh", "参孙" },
            { "SamFemaleNicknamede", "Sammy" }, { "SamMaleNicknamede", "Sammy" }, { "SamFemaleNicknameen", "Sammy" }, { "SamMaleNicknameen", "Sammy" }, { "SamFemaleNicknamees", "Sammy" }, { "SamMaleNicknamees", "Sammy" }, { "SamFemaleNicknamefr", "Sammy" }, { "SamMaleNicknamefr", "Sammy" }, { "SamFemaleNicknamehu", "Sammy" }, { "SamMaleNicknamehu", "Sammy" }, { "SamFemaleNicknameit", "Sammy" }, { "SamMaleNicknameit", "Sammy" }, { "SamFemaleNicknameja", "サミー" }, { "SamMaleNicknameja", "サミー" }, { "SamFemaleNicknameko", "새미" }, { "SamMaleNicknameko", "새미" }, { "SamFemaleNicknamept", "Sammy" }, { "SamMaleNicknamept", "Sammy" }, { "SamFemaleNicknameru", "Сэмми" }, { "SamMaleNicknameru", "Сэмми" }, { "SamFemaleNicknametr", "Sammy" }, { "SamMaleNicknametr", "Sammy" }, { "SamFemaleNicknamezh", "小萨" }, { "SamMaleNicknamezh", "萨米" },
            { "SandyFemaleNamede", "Sandy" }, { "SandyMaleNamede", "Sandro" }, { "SandyFemaleNameen", "Sandy" }, { "SandyMaleNameen", "Sandro" }, { "SandyFemaleNamees", "Sandy" }, { "SandyMaleNamees", "Sandro" }, { "SandyFemaleNamefr", "Sandy" }, { "SandyMaleNamefr", "Sandro" }, { "SandyFemaleNamehu", "Sandy" }, { "SandyMaleNamehu", "Sandro" }, { "SandyFemaleNameit", "Sandy" }, { "SandyMaleNameit", "Sandro" }, { "SandyFemaleNameja", "サンディ" }, { "SandyMaleNameja", "サンドロ" }, { "SandyFemaleNameko", "샌디" }, { "SandyMaleNameko", "산드로" }, { "SandyFemaleNamept", "Sandy" }, { "SandyMaleNamept", "Sandro" }, { "SandyFemaleNameru", "Сэнди" }, { "SandyMaleNameru", "Сандро" }, { "SandyFemaleNametr", "Sandy" }, { "SandyMaleNametr", "Sandro" }, { "SandyFemaleNamezh", "桑迪" }, { "SandyMaleNamezh", "桑德罗" },
            { "SariFemaleNamede", "Sari" }, { "SariMaleNamede", "Sire" }, { "SariFemaleNameen", "Sari" }, { "SariMaleNameen", "Sire" }, { "SariFemaleNamees", "Sari" }, { "SariMaleNamees", "Sire" }, { "SariFemaleNamefr", "Sari" }, { "SariMaleNamefr", "Sire" }, { "SariFemaleNamehu", "Sari" }, { "SariMaleNamehu", "Sire" }, { "SariFemaleNameit", "Sari" }, { "SariMaleNameit", "Sire" }, { "SariFemaleNameja", "サリー" }, { "SariMaleNameja", "陛下" }, { "SariFemaleNameko", "사리" }, { "SariMaleNameko", "폐하" }, { "SariFemaleNamept", "Sari" }, { "SariMaleNamept", "Sire" }, { "SariFemaleNameru", "Сари" }, { "SariMaleNameru", "Сир" }, { "SariFemaleNametr", "Sari" }, { "SariMaleNametr", "Sire" }, { "SariFemaleNamezh", "纱丽" }, { "SariMaleNamezh", "陛下" },
            { "ScarlettFemaleNamede", "Scarlett" }, { "ScarlettMaleNamede", "Scott" }, { "ScarlettFemaleNameen", "Scarlett" }, { "ScarlettMaleNameen", "Scott" }, { "ScarlettFemaleNamees", "Scarlett" }, { "ScarlettMaleNamees", "Scott" }, { "ScarlettFemaleNamefr", "Scarlett" }, { "ScarlettMaleNamefr", "Scott" }, { "ScarlettFemaleNamehu", "Scarlett" }, { "ScarlettMaleNamehu", "Scott" }, { "ScarlettFemaleNameit", "Scarlett" }, { "ScarlettMaleNameit", "Scott" }, { "ScarlettFemaleNameja", "スカーレット" }, { "ScarlettMaleNameja", "スコット" }, { "ScarlettFemaleNameko", "스칼렛" }, { "ScarlettMaleNameko", "스콧" }, { "ScarlettFemaleNamept", "Scarlett" }, { "ScarlettMaleNamept", "Scott" }, { "ScarlettFemaleNameru", "Скарлетт" }, { "ScarlettMaleNameru", "Скотт" }, { "ScarlettFemaleNametr", "Scarlett" }, { "ScarlettMaleNametr", "Scott" }, { "ScarlettFemaleNamezh", "斯嘉丽" }, { "ScarlettMaleNamezh", "斯科特" },
            { "SeanFemaleNamede", "Shea" }, { "SeanMaleNamede", "Sean" }, { "SeanFemaleNameen", "Shea" }, { "SeanMaleNameen", "Sean" }, { "SeanFemaleNamees", "Shea" }, { "SeanMaleNamees", "Sean" }, { "SeanFemaleNamefr", "Shea" }, { "SeanMaleNamefr", "Sean" }, { "SeanFemaleNamehu", "Shea" }, { "SeanMaleNamehu", "Sean" }, { "SeanFemaleNameit", "Shea" }, { "SeanMaleNameit", "Sean" }, { "SeanFemaleNameja", "シア" }, { "SeanMaleNameja", "ショーン" }, { "SeanFemaleNameko", "셰이" }, { "SeanMaleNameko", "숀" }, { "SeanFemaleNamept", "Shea" }, { "SeanMaleNamept", "Sean" }, { "SeanFemaleNameru", "Ши" }, { "SeanMaleNameru", "Шон" }, { "SeanFemaleNametr", "Shea" }, { "SeanMaleNametr", "Sean" }, { "SeanFemaleNamezh", "谢亚" }, { "SeanMaleNamezh", "肖恩" },
            { "SebastianFemaleNamede", "Sabrina" }, { "SebastianMaleNamede", "Sebastian" }, { "SebastianFemaleNameen", "Sabrina" }, { "SebastianMaleNameen", "Sebastian" }, { "SebastianFemaleNamees", "Sabrina" }, { "SebastianMaleNamees", "Sebastian" }, { "SebastianFemaleNamefr", "Sabrina" }, { "SebastianMaleNamefr", "Sebastian" }, { "SebastianFemaleNamehu", "Sabrina" }, { "SebastianMaleNamehu", "Sebastian" }, { "SebastianFemaleNameit", "Sabrina" }, { "SebastianMaleNameit", "Sebastian" }, { "SebastianFemaleNameja", "サブリナ" }, { "SebastianMaleNameja", "セバスチャン" }, { "SebastianFemaleNameko", "사브리나" }, { "SebastianMaleNameko", "세바스찬" }, { "SebastianFemaleNamept", "Sabrina" }, { "SebastianMaleNamept", "Sebastian" }, { "SebastianFemaleNameru", "Сабрина" }, { "SebastianMaleNameru", "Себастиан" }, { "SebastianFemaleNametr", "Sabrina" }, { "SebastianMaleNametr", "Sebastian" }, { "SebastianFemaleNamezh", "塞布瑞娜" }, { "SebastianMaleNamezh", "塞巴斯蒂安" },
            { "SebastianFemaleNicknamede", "Sabby" }, { "SebastianMaleNicknamede", "Sebby" }, { "SebastianFemaleNicknameen", "Sabby" }, { "SebastianMaleNicknameen", "Sebby" }, { "SebastianFemaleNicknamees", "Sabby" }, { "SebastianMaleNicknamees", "Sebby" }, { "SebastianFemaleNicknamefr", "Sabby" }, { "SebastianMaleNicknamefr", "Sebby" }, { "SebastianFemaleNicknamehu", "Sabby" }, { "SebastianMaleNicknamehu", "Sebby" }, { "SebastianFemaleNicknameit", "Sabby" }, { "SebastianMaleNicknameit", "Sebby" }, { "SebastianFemaleNicknameja", "サビー" }, { "SebastianMaleNicknameja", "セビー" }, { "SebastianFemaleNicknameko", "사비" }, { "SebastianMaleNicknameko", "세비" }, { "SebastianFemaleNicknamept", "Sabby" }, { "SebastianMaleNicknamept", "Sebby" }, { "SebastianFemaleNicknameru", "Сэбби" }, { "SebastianMaleNicknameru", "Себби" }, { "SebastianFemaleNicknametr", "Sabby" }, { "SebastianMaleNicknametr", "Sebby" }, { "SebastianFemaleNicknamezh", "塞比" }, { "SebastianMaleNicknamezh", "塞比" },
            { "ShaneFemaleNamede", "Shane" }, { "ShaneMaleNamede", "Shane" }, { "ShaneFemaleNameen", "Shane" }, { "ShaneMaleNameen", "Shane" }, { "ShaneFemaleNamees", "Shane" }, { "ShaneMaleNamees", "Shane" }, { "ShaneFemaleNamefr", "Shane" }, { "ShaneMaleNamefr", "Shane" }, { "ShaneFemaleNamehu", "Shane" }, { "ShaneMaleNamehu", "Shane" }, { "ShaneFemaleNameit", "Shane" }, { "ShaneMaleNameit", "Shane" }, { "ShaneFemaleNameja", "シェーン" }, { "ShaneMaleNameja", "シェーン" }, { "ShaneFemaleNameko", "셰인" }, { "ShaneMaleNameko", "셰인" }, { "ShaneFemaleNamept", "Shane" }, { "ShaneMaleNamept", "Shane" }, { "ShaneFemaleNameru", "Шейн" }, { "ShaneMaleNameru", "Шейн" }, { "ShaneFemaleNametr", "Shane" }, { "ShaneMaleNametr", "Shane" }, { "ShaneFemaleNamezh", "谢恩" }, { "ShaneMaleNamezh", "谢恩" },
            { "ShaniceFemaleNamede", "Shanice" }, { "ShaniceMaleNamede", "Shaun" }, { "ShaniceFemaleNameen", "Shanice" }, { "ShaniceMaleNameen", "Shaun" }, { "ShaniceFemaleNamees", "Shanice" }, { "ShaniceMaleNamees", "Shaun" }, { "ShaniceFemaleNamefr", "Shanice" }, { "ShaniceMaleNamefr", "Shaun" }, { "ShaniceFemaleNamehu", "Shanice" }, { "ShaniceMaleNamehu", "Shaun" }, { "ShaniceFemaleNameit", "Shanice" }, { "ShaniceMaleNameit", "Shaun" }, { "ShaniceFemaleNameja", "シャニース" }, { "ShaniceMaleNameja", "ショーン" }, { "ShaniceFemaleNameko", "샤니스" }, { "ShaniceMaleNameko", "숀" }, { "ShaniceFemaleNamept", "Shanice" }, { "ShaniceMaleNamept", "Shaun" }, { "ShaniceFemaleNameru", "Шанис" }, { "ShaniceMaleNameru", "Шон" }, { "ShaniceFemaleNametr", "Shanice" }, { "ShaniceMaleNametr", "Shaun" }, { "ShaniceFemaleNamezh", "莎妮丝" }, { "ShaniceMaleNamezh", "肖恩" },
            { "ShiroFemaleNamede", "Shyla" }, { "ShiroMaleNamede", "Shiro" }, { "ShiroFemaleNameen", "Shyla" }, { "ShiroMaleNameen", "Shiro" }, { "ShiroFemaleNamees", "Shyla" }, { "ShiroMaleNamees", "Shiro" }, { "ShiroFemaleNamefr", "Shyla" }, { "ShiroMaleNamefr", "Shiro" }, { "ShiroFemaleNamehu", "Shyla" }, { "ShiroMaleNamehu", "Shiro" }, { "ShiroFemaleNameit", "Shyla" }, { "ShiroMaleNameit", "Shiro" }, { "ShiroFemaleNameja", "シャイラ" }, { "ShiroMaleNameja", "シロ" }, { "ShiroFemaleNameko", "샤일라" }, { "ShiroMaleNameko", "시로" }, { "ShiroFemaleNamept", "Shyla" }, { "ShiroMaleNamept", "Shiro" }, { "ShiroFemaleNameru", "Шила" }, { "ShiroMaleNameru", "Широ" }, { "ShiroFemaleNametr", "Shyla" }, { "ShiroMaleNametr", "Shiro" }, { "ShiroFemaleNamezh", "希拉" }, { "ShiroMaleNamezh", "白" },
            { "SnailFemaleNamede", "Schnecke" }, { "SnailMaleNamede", "Schnecke" }, { "SnailFemaleNameen", "Snail" }, { "SnailMaleNameen", "Snail" }, { "SnailFemaleNamees", "Caracola" }, { "SnailMaleNamees", "Caracol" }, { "SnailFemaleNamefr", "Snail" }, { "SnailMaleNamefr", "Snail" }, { "SnailFemaleNamehu", "Csiga" }, { "SnailMaleNamehu", "Csiga" }, { "SnailFemaleNameit", "Lumaca" }, { "SnailMaleNameit", "Lumaca" }, { "SnailFemaleNameja", "スネイル" }, { "SnailMaleNameja", "スネイル" }, { "SnailFemaleNameko", "스네일" }, { "SnailMaleNameko", "스네일" }, { "SnailFemaleNamept", "Caracola" }, { "SnailMaleNamept", "Caracol" }, { "SnailFemaleNameru", "Улиткин" }, { "SnailMaleNameru", "Улиткин" }, { "SnailFemaleNametr", "Salyangoz" }, { "SnailMaleNametr", "Salyangoz" }, { "SnailFemaleNamezh", "蜗牛" }, { "SnailMaleNamezh", "蜗牛" },
            { "SonnyFemaleNamede", "Sonia" }, { "SonnyMaleNamede", "Sonny" }, { "SonnyFemaleNameen", "Sonia" }, { "SonnyMaleNameen", "Sonny" }, { "SonnyFemaleNamees", "Sonia" }, { "SonnyMaleNamees", "Sonny" }, { "SonnyFemaleNamefr", "Sonia" }, { "SonnyMaleNamefr", "Sonny" }, { "SonnyFemaleNamehu", "Sonia" }, { "SonnyMaleNamehu", "Sonny" }, { "SonnyFemaleNameit", "Sonia" }, { "SonnyMaleNameit", "Sonny" }, { "SonnyFemaleNameja", "ソニア" }, { "SonnyMaleNameja", "ソニー" }, { "SonnyFemaleNameko", "소니아" }, { "SonnyMaleNameko", "소니" }, { "SonnyFemaleNamept", "Sonia" }, { "SonnyMaleNamept", "Sonny" }, { "SonnyFemaleNameru", "Соня" }, { "SonnyMaleNameru", "Сонни" }, { "SonnyFemaleNametr", "Sonia" }, { "SonnyMaleNametr", "Sonny" }, { "SonnyFemaleNamezh", "索尼娅" }, { "SonnyMaleNamezh", "桑尼" },
            { "SophiaFemaleNamede", "Sophia" }, { "SophiaMaleNamede", "Soren" }, { "SophiaFemaleNameen", "Sophia" }, { "SophiaMaleNameen", "Soren" }, { "SophiaFemaleNamees", "Sophia" }, { "SophiaMaleNamees", "Soren" }, { "SophiaFemaleNamefr", "Sophia" }, { "SophiaMaleNamefr", "Soren" }, { "SophiaFemaleNamehu", "Sophia" }, { "SophiaMaleNamehu", "Soren" }, { "SophiaFemaleNameit", "Sophia" }, { "SophiaMaleNameit", "Soren" }, { "SophiaFemaleNameja", "知恵" }, { "SophiaMaleNameja", "ソレン" }, { "SophiaFemaleNameko", "지혜" }, { "SophiaMaleNameko", "소렌" }, { "SophiaFemaleNamept", "Sophia" }, { "SophiaMaleNamept", "Soren" }, { "SophiaFemaleNameru", "Соня" }, { "SophiaMaleNameru", "Сорен" }, { "SophiaFemaleNametr", "Sophia" }, { "SophiaMaleNametr", "Soren" }, { "SophiaFemaleNamezh", "智慧" }, { "SophiaMaleNamezh", "索伦" },
            { "SusanFemaleNamede", "Susan" }, { "SusanMaleNamede", "Suvan" }, { "SusanFemaleNameen", "Susan" }, { "SusanMaleNameen", "Suvan" }, { "SusanFemaleNamees", "Susan" }, { "SusanMaleNamees", "Suvan" }, { "SusanFemaleNamefr", "Susan" }, { "SusanMaleNamefr", "Suvan" }, { "SusanFemaleNamehu", "Susan" }, { "SusanMaleNamehu", "Suvan" }, { "SusanFemaleNameit", "Susan" }, { "SusanMaleNameit", "Suvan" }, { "SusanFemaleNameja", "スーザン" }, { "SusanMaleNameja", "スヴァン" }, { "SusanFemaleNameko", "수잔" }, { "SusanMaleNameko", "수반" }, { "SusanFemaleNamept", "Susan" }, { "SusanMaleNamept", "Suvan" }, { "SusanFemaleNameru", "Сьюзан" }, { "SusanMaleNameru", "Суван" }, { "SusanFemaleNametr", "Susan" }, { "SusanMaleNametr", "Suvan" }, { "SusanFemaleNamezh", "苏珊" }, { "SusanMaleNamezh", "苏万" },
            { "TortsFemaleNamede", "Torts" }, { "TortsMaleNamede", "Torts" }, { "TortsFemaleNameen", "Torts" }, { "TortsMaleNameen", "Torts" }, { "TortsFemaleNamees", "Torts" }, { "TortsMaleNamees", "Torts" }, { "TortsFemaleNamefr", "Torts" }, { "TortsMaleNamefr", "Torts" }, { "TortsFemaleNamehu", "Torts" }, { "TortsMaleNamehu", "Torts" }, { "TortsFemaleNameit", "Torts" }, { "TortsMaleNameit", "Torts" }, { "TortsFemaleNameja", "不法行為法" }, { "TortsMaleNameja", "不法行為法" }, { "TortsFemaleNameko", "불법행위" }, { "TortsMaleNameko", "불법행위" }, { "TortsFemaleNamept", "Torts" }, { "TortsMaleNamept", "Torts" }, { "TortsFemaleNameru", "Деликты" }, { "TortsMaleNameru", "Деликты" }, { "TortsFemaleNametr", "Torts" }, { "TortsMaleNametr", "Torts" }, { "TortsFemaleNamezh", "侵权法" }, { "TortsMaleNamezh", "侵权法" },
            { "TrinnieFemaleNamede", "Trinnie" }, { "TrinnieMaleNamede", "Trent" }, { "TrinnieFemaleNameen", "Trinnie" }, { "TrinnieMaleNameen", "Trent" }, { "TrinnieFemaleNamees", "Trinnie" }, { "TrinnieMaleNamees", "Trent" }, { "TrinnieFemaleNamefr", "Trinnie" }, { "TrinnieMaleNamefr", "Trent" }, { "TrinnieFemaleNamehu", "Trinnie" }, { "TrinnieMaleNamehu", "Trent" }, { "TrinnieFemaleNameit", "Trinnie" }, { "TrinnieMaleNameit", "Trent" }, { "TrinnieFemaleNameja", "トリニー" }, { "TrinnieMaleNameja", "トレント" }, { "TrinnieFemaleNameko", "트리니" }, { "TrinnieMaleNameko", "트렌트" }, { "TrinnieFemaleNamept", "Trinnie" }, { "TrinnieMaleNamept", "Trent" }, { "TrinnieFemaleNameru", "Трини" }, { "TrinnieMaleNameru", "Трент" }, { "TrinnieFemaleNametr", "Trinnie" }, { "TrinnieMaleNametr", "Trent" }, { "TrinnieFemaleNamezh", "翠妮" }, { "TrinnieMaleNamezh", "特伦特" },
            { "UndreyaFemaleNamede", "Undreya" }, { "UndreyaMaleNamede", "Uchenna" }, { "UndreyaFemaleNameen", "Undreya" }, { "UndreyaMaleNameen", "Uchenna" }, { "UndreyaFemaleNamees", "Undreya" }, { "UndreyaMaleNamees", "Uchenna" }, { "UndreyaFemaleNamefr", "Undreya" }, { "UndreyaMaleNamefr", "Uchenna" }, { "UndreyaFemaleNamehu", "Undreya" }, { "UndreyaMaleNamehu", "Uchenna" }, { "UndreyaFemaleNameit", "Undreya" }, { "UndreyaMaleNameit", "Uchenna" }, { "UndreyaFemaleNameja", "アンデレヤ" }, { "UndreyaMaleNameja", "心" }, { "UndreyaFemaleNameko", "언드레야" }, { "UndreyaMaleNameko", "마음" }, { "UndreyaFemaleNamept", "Undreya" }, { "UndreyaMaleNamept", "Uchenna" }, { "UndreyaFemaleNameru", "Ундрея" }, { "UndreyaMaleNameru", "Разум" }, { "UndreyaFemaleNametr", "Undreya" }, { "UndreyaMaleNametr", "Uchenna" }, { "UndreyaFemaleNamezh", "安德蕾雅" }, { "UndreyaMaleNamezh", "心靈" },
            { "VeronicaFemaleNamede", "Veronica" }, { "VeronicaMaleNamede", "Vernon" }, { "VeronicaFemaleNameen", "Veronica" }, { "VeronicaMaleNameen", "Vernon" }, { "VeronicaFemaleNamees", "Veronica" }, { "VeronicaMaleNamees", "Vernon" }, { "VeronicaFemaleNamefr", "Veronica" }, { "VeronicaMaleNamefr", "Vernon" }, { "VeronicaFemaleNamehu", "Veronica" }, { "VeronicaMaleNamehu", "Vernon" }, { "VeronicaFemaleNameit", "Veronica" }, { "VeronicaMaleNameit", "Vernon" }, { "VeronicaFemaleNameja", "ヴェロニカ" }, { "VeronicaMaleNameja", "ヴァーノン" }, { "VeronicaFemaleNameko", "베로니카" }, { "VeronicaMaleNameko", "버논" }, { "VeronicaFemaleNamept", "Veronica" }, { "VeronicaMaleNamept", "Vernon" }, { "VeronicaFemaleNameru", "Вероника" }, { "VeronicaMaleNameru", "Вернон" }, { "VeronicaFemaleNametr", "Veronica" }, { "VeronicaMaleNametr", "Vernon" }, { "VeronicaFemaleNamezh", "维罗妮卡" }, { "VeronicaMaleNamezh", "弗农" },
            { "VictorFemaleNamede", "Victoria" }, { "VictorMaleNamede", "Victor" }, { "VictorFemaleNameen", "Victoria" }, { "VictorMaleNameen", "Victor" }, { "VictorFemaleNamees", "Victoria" }, { "VictorMaleNamees", "Victor" }, { "VictorFemaleNamefr", "Victoria" }, { "VictorMaleNamefr", "Victor" }, { "VictorFemaleNamehu", "Victoria" }, { "VictorMaleNamehu", "Victor" }, { "VictorFemaleNameit", "Victoria" }, { "VictorMaleNameit", "Victor" }, { "VictorFemaleNameja", "ビクトリア" }, { "VictorMaleNameja", "ビクター" }, { "VictorFemaleNameko", "빅토리아" }, { "VictorMaleNameko", "빅터" }, { "VictorFemaleNamept", "Victoria" }, { "VictorMaleNamept", "Victor" }, { "VictorFemaleNameru", "Виктория" }, { "VictorMaleNameru", "Виктор" }, { "VictorFemaleNametr", "Victoria" }, { "VictorMaleNametr", "Victor" }, { "VictorFemaleNamezh", "维多利亚" }, { "VictorMaleNamezh", "维克多" },
            { "VincentFemaleNamede", "Vivianna" }, { "VincentMaleNamede", "Vincent" }, { "VincentFemaleNameen", "Vivianna" }, { "VincentMaleNameen", "Vincent" }, { "VincentFemaleNamees", "Vivianna" }, { "VincentMaleNamees", "Vincent" }, { "VincentFemaleNamefr", "Vivianna" }, { "VincentMaleNamefr", "Vincent" }, { "VincentFemaleNamehu", "Vivianna" }, { "VincentMaleNamehu", "Vincent" }, { "VincentFemaleNameit", "Vivianna" }, { "VincentMaleNameit", "Vincent" }, { "VincentFemaleNameja", "ヴィヴィアナ" }, { "VincentMaleNameja", "ヴィンセント" }, { "VincentFemaleNameko", "비비안나" }, { "VincentMaleNameko", "빈센트" }, { "VincentFemaleNamept", "Vivianna" }, { "VincentMaleNamept", "Vincent" }, { "VincentFemaleNameru", "Вивианна" }, { "VincentMaleNameru", "Винсент" }, { "VincentFemaleNametr", "Vivianna" }, { "VincentMaleNametr", "Vincent" }, { "VincentFemaleNamezh", "瓦莱莉" }, { "VincentMaleNamezh", "文森特" },
            { "VincentFemaleNicknamede", "Vivi" }, { "VincentMaleNicknamede", "Vinci" }, { "VincentFemaleNicknameen", "Vivi" }, { "VincentMaleNicknameen", "Vinci" }, { "VincentFemaleNicknamees", "Vivi" }, { "VincentMaleNicknamees", "Vinci" }, { "VincentFemaleNicknamefr", "Vivi" }, { "VincentMaleNicknamefr", "Vinci" }, { "VincentFemaleNicknamehu", "Vivi" }, { "VincentMaleNicknamehu", "Vinci" }, { "VincentFemaleNicknameit", "Vivi" }, { "VincentMaleNicknameit", "Vinci" }, { "VincentFemaleNicknameja", "ヴィヴィ" }, { "VincentMaleNicknameja", "ヴィンチ" }, { "VincentFemaleNicknameko", "비비" }, { "VincentMaleNicknameko", "빈치" }, { "VincentFemaleNicknamept", "Vivi" }, { "VincentMaleNicknamept", "Vinci" }, { "VincentFemaleNicknameru", "Виви" }, { "VincentMaleNicknameru", "Винчи" }, { "VincentFemaleNicknametr", "Vivi" }, { "VincentMaleNicknametr", "Vinci" }, { "VincentFemaleNicknamezh", "莱莉" }, { "VincentMaleNicknamezh", "文西" },
            { "WelwickFemaleNamede", "Welwick" }, { "WelwickMaleNamede", "Welwick" }, { "WelwickFemaleNameen", "Welwick" }, { "WelwickMaleNameen", "Welwick" }, { "WelwickFemaleNamees", "Welwick" }, { "WelwickMaleNamees", "Welwick" }, { "WelwickFemaleNamefr", "Welwick" }, { "WelwickMaleNamefr", "Welwick" }, { "WelwickFemaleNamehu", "Welwick" }, { "WelwickMaleNamehu", "Welwick" }, { "WelwickFemaleNameit", "Welwick" }, { "WelwickMaleNameit", "Welwick" }, { "WelwickFemaleNameja", "ようこそ" }, { "WelwickMaleNameja", "ようこそ" }, { "WelwickFemaleNameko", "환영합니다" }, { "WelwickMaleNameko", "환영합니다" }, { "WelwickFemaleNamept", "Welwick" }, { "WelwickMaleNamept", "Welwick" }, { "WelwickFemaleNameru", "Добро пожаловать" }, { "WelwickMaleNameru", "Добро пожаловать" }, { "WelwickFemaleNametr", "Welwick" }, { "WelwickMaleNametr", "Welwick" }, { "WelwickFemaleNamezh", "欢迎" }, { "WelwickMaleNamezh", "欢迎" },
            { "WillyFemaleNamede", "Wilma" }, { "WillyMaleNamede", "Willy" }, { "WillyFemaleNameen", "Wilma" }, { "WillyMaleNameen", "Willy" }, { "WillyFemaleNamees", "Wilma" }, { "WillyMaleNamees", "Willy" }, { "WillyFemaleNamefr", "Wilma" }, { "WillyMaleNamefr", "Willy" }, { "WillyFemaleNamehu", "Wilma" }, { "WillyMaleNamehu", "Willy" }, { "WillyFemaleNameit", "Wilma" }, { "WillyMaleNameit", "Willy" }, { "WillyFemaleNameja", "ウィルマ" }, { "WillyMaleNameja", "ウィリー" }, { "WillyFemaleNameko", "윌마" }, { "WillyMaleNameko", "윌리" }, { "WillyFemaleNamept", "Wilma" }, { "WillyMaleNamept", "Willy" }, { "WillyFemaleNameru", "Вилма" }, { "WillyMaleNameru", "Вилли" }, { "WillyFemaleNametr", "Wilma" }, { "WillyMaleNametr", "Willy" }, { "WillyFemaleNamezh", "维莉" }, { "WillyMaleNamezh", "威利" },
            { "WizardFemalede", "Hexe" }, { "WizardMalede", "Zauberer" }, { "WizardFemaleen", "Witch" }, { "WizardMaleen", "Wizard" }, { "WizardFemalees", "Rasmodia" }, { "WizardMalees", "Rasmodius" }, { "WizardFemalefr", "Sorcière" }, { "WizardMalefr", "Sorcier" }, { "WizardFemalehu", "Boszorkány" }, { "WizardMalehu", "Varázsló" }, { "WizardFemaleit", "Strega" }, { "WizardMaleit", "Mago" }, { "WizardFemaleja", "魔女" }, { "WizardMaleja", "魔術師" }, { "WizardFemaleko", "마녀" }, { "WizardMaleko", "마법사" }, { "WizardFemalept", "Witch" }, { "WizardMalept", "Wizard" }, { "WizardFemaleru", "ведьма" }, { "WizardMaleru", "Волшебник" }, { "WizardFemaletr", "Cadı" }, { "WizardMaletr", "Büyücü" }, { "WizardFemalezh", "巫婆" }, { "WizardMalezh", "男巫" },
            { "WizardFemaleFirstnamede", "Magna" }, { "WizardMaleFirstnamede", "Magnus" }, { "WizardFemaleFirstnameen", "Magna" }, { "WizardMaleFirstnameen", "Magnus" }, { "WizardFemaleFirstnamees", "Magna" }, { "WizardMaleFirstnamees", "Magnus" }, { "WizardFemaleFirstnamefr", "Magna" }, { "WizardMaleFirstnamefr", "Magnus" }, { "WizardFemaleFirstnamehu", "Magna" }, { "WizardMaleFirstnamehu", "Magnus" }, { "WizardFemaleFirstnameit", "Magna" }, { "WizardMaleFirstnameit", "Magnus" }, { "WizardFemaleFirstnameja", "マグナ" }, { "WizardMaleFirstnameja", "マグヌス" }, { "WizardFemaleFirstnameko", "마그나" }, { "WizardMaleFirstnameko", "마그누스" }, { "WizardFemaleFirstnamept", "Magna" }, { "WizardMaleFirstnamept", "Magnus" }, { "WizardFemaleFirstnameru", "Магна" }, { "WizardMaleFirstnameru", "Магнус" }, { "WizardFemaleFirstnametr", "Magna" }, { "WizardMaleFirstnametr", "Magnus" }, { "WizardFemaleFirstnamezh", "马格纳" }, { "WizardMaleFirstnamezh", "马格努斯" },
            { "WizardFemaleNamede", "Rasmodia" }, { "WizardMaleNamede", "Rasmodius" }, { "WizardFemaleNameen", "Rasmodia" }, { "WizardMaleNameen", "Rasmodius" }, { "WizardFemaleNamees", "Rasmodia" }, { "WizardMaleNamees", "Rasmodius" }, { "WizardFemaleNamefr", "Rasmodia" }, { "WizardMaleNamefr", "Rasmodius" }, { "WizardFemaleNamehu", "Rasmodia" }, { "WizardMaleNamehu", "Rasmodius" }, { "WizardFemaleNameit", "Rasmodia" }, { "WizardMaleNameit", "Rasmodius" }, { "WizardFemaleNameja", "ラスモディア" }, { "WizardMaleNameja", "ラスモディウス" }, { "WizardFemaleNameko", "라스모디아" }, { "WizardMaleNameko", "라스모디우스" }, { "WizardFemaleNamept", "Rasmodia" }, { "WizardMaleNamept", "Rasmodius" }, { "WizardFemaleNameru", "Расмодия" }, { "WizardMaleNameru", "Расмодиус" }, { "WizardFemaleNametr", "Rasmodia" }, { "WizardMaleNametr", "Rasmodius" }, { "WizardFemaleNamezh", "拉斯莫迪娅" }, { "WizardMaleNamezh", "拉斯莫迪乌斯" },
            { "WizardFemaleNicknamede", "Razzy" }, { "WizardMaleNicknamede", "Razzy" }, { "WizardFemaleNicknameen", "Razzy" }, { "WizardMaleNicknameen", "Razzy" }, { "WizardFemaleNicknamees", "Razzy" }, { "WizardMaleNicknamees", "Razzy" }, { "WizardFemaleNicknamefr", "Razzy" }, { "WizardMaleNicknamefr", "Razzy" }, { "WizardFemaleNicknamehu", "Razzy" }, { "WizardMaleNicknamehu", "Razzy" }, { "WizardFemaleNicknameit", "Razzy" }, { "WizardMaleNicknameit", "Razzy" }, { "WizardFemaleNicknameja", "ラジー" }, { "WizardMaleNicknameja", "ラジー" }, { "WizardFemaleNicknameko", "라지" }, { "WizardMaleNicknameko", "라지" }, { "WizardFemaleNicknamept", "Razzy" }, { "WizardMaleNicknamept", "Razzy" }, { "WizardFemaleNicknameru", "Раззи" }, { "WizardMaleNicknameru", "Раззи" }, { "WizardFemaleNicknametr", "Razzy" }, { "WizardMaleNicknametr", "Razzy" }, { "WizardFemaleNicknamezh", "拉娅" }, { "WizardMaleNicknamezh", "拉兹" },
            { "YsabelleFemaleNamede", "Ysabelle" }, { "YsabelleMaleNamede", "Yiannis" }, { "YsabelleFemaleNameen", "Ysabelle" }, { "YsabelleMaleNameen", "Yiannis" }, { "YsabelleFemaleNamees", "Ysabelle" }, { "YsabelleMaleNamees", "Yiannis" }, { "YsabelleFemaleNamefr", "Ysabelle" }, { "YsabelleMaleNamefr", "Yiannis" }, { "YsabelleFemaleNamehu", "Ysabelle" }, { "YsabelleMaleNamehu", "Yiannis" }, { "YsabelleFemaleNameit", "Ysabelle" }, { "YsabelleMaleNameit", "Yiannis" }, { "YsabelleFemaleNameja", "イザベル" }, { "YsabelleMaleNameja", "イアニス" }, { "YsabelleFemaleNameko", "이사벨" }, { "YsabelleMaleNameko", "야니스" }, { "YsabelleFemaleNamept", "Ysabelle" }, { "YsabelleMaleNamept", "Yiannis" }, { "YsabelleFemaleNameru", "Изабель" }, { "YsabelleMaleNameru", "Яннис" }, { "YsabelleFemaleNametr", "Ysabelle" }, { "YsabelleMaleNametr", "Yiannis" }, { "YsabelleFemaleNamezh", "伊莎贝尔" }, { "YsabelleMaleNamezh", "扬尼斯" },
            { "YuumaFemaleNamede", "Yuna" }, { "YuumaMaleNamede", "Yuuma" }, { "YuumaFemaleNameen", "Yuna" }, { "YuumaMaleNameen", "Yuuma" }, { "YuumaFemaleNamees", "Yuna" }, { "YuumaMaleNamees", "Yuuma" }, { "YuumaFemaleNamefr", "Yuna" }, { "YuumaMaleNamefr", "Yuuma" }, { "YuumaFemaleNamehu", "Yuna" }, { "YuumaMaleNamehu", "Yuuma" }, { "YuumaFemaleNameit", "Yuna" }, { "YuumaMaleNameit", "Yuuma" }, { "YuumaFemaleNameja", "ユナ" }, { "YuumaMaleNameja", "ユウマ" }, { "YuumaFemaleNameko", "유나" }, { "YuumaMaleNameko", "유마" }, { "YuumaFemaleNamept", "Yuna" }, { "YuumaMaleNamept", "Yuuma" }, { "YuumaFemaleNameru", "Юна" }, { "YuumaMaleNameru", "Юма" }, { "YuumaFemaleNametr", "Yuna" }, { "YuumaMaleNametr", "Yuuma" }, { "YuumaFemaleNamezh", "由奈" }, { "YuumaMaleNamezh", "悠马" },
            { "ZayneFemaleNamede", "Zayra" }, { "ZayneMaleNamede", "Zayne" }, { "ZayneFemaleNameen", "Zayra" }, { "ZayneMaleNameen", "Zayne" }, { "ZayneFemaleNamees", "Zayra" }, { "ZayneMaleNamees", "Zayne" }, { "ZayneFemaleNamefr", "Zayra" }, { "ZayneMaleNamefr", "Zayne" }, { "ZayneFemaleNamehu", "Zayra" }, { "ZayneMaleNamehu", "Zayne" }, { "ZayneFemaleNameit", "Zayra" }, { "ZayneMaleNameit", "Zayne" }, { "ZayneFemaleNameja", "ザイラ" }, { "ZayneMaleNameja", "ゼイン" }, { "ZayneFemaleNameko", "자이라" }, { "ZayneMaleNameko", "제인" }, { "ZayneFemaleNamept", "Zayra" }, { "ZayneMaleNamept", "Zayne" }, { "ZayneFemaleNameru", "Зайра" }, { "ZayneMaleNameru", "Зейн" }, { "ZayneFemaleNametr", "Zayra" }, { "ZayneMaleNametr", "Zayne" }, { "ZayneFemaleNamezh", "扎伊拉" }, { "ZayneMaleNamezh", "泽恩" },
        };
        public static Dictionary<string, string> villagers = new() { };
        public static readonly List<string> words = new() { "Marriage" };
        public static readonly List<string> aerobicGroupRAM = new() { "Veronica" };
        public static readonly List<string> aerobicGroupSVE = new() { "Claire", "Olivia" };
        public readonly List<string> bachelorettes = new() { "Abigail", "Emily", "Haley", "Leah", "Maru", "Penny" };
        public readonly List<string> bachelorettesRSV = new() { "Alissa", "Blair", "Corine", "Flor", "Kiarra", "Maddie", "Ysabelle" };
        public readonly List<string> bachelorettesSVE = new() { "Olivia" };
        public readonly List<string> bachelors = new() { "Alex", "Elliott", "Harvey", "Sam", "Sebastian", "Shane" };
        public readonly List<string> bachelorsRSV = new() { "Ian", "Jeric", "June", "Kenneth", "Philip", "Sean", "Shiro" };
        public readonly List<string> bachelorsSVE = new() { "Victor" };
        public static readonly List<string> dacvillagers = new() { "Caroline" };
        public static readonly List<string> dajvillagers = new() { "Jodi" };
        public static readonly List<string> lflvillagers = new() { "Clint", "Gus", "Lewis", "Linus", "Marnie", "Pam", "Sandy", "Willy", "Wizard" };
        public static readonly List<string> mmovillagers = new() { "Morris" };
        public static readonly List<string> ramvillagers = new() { "Ram", "Robin" };
        public static readonly List<string> razvillagers = new() { "Wizard" };
        public static readonly List<string> svevillagers = new() { "GuntherSilvian", "MarlonFay", "Morris", "MorrisTod", "Wizard" };
        public static string bachelorettesGender;
        public static string bachelorsGender;
        public static string playerGender;
        public static string playerName;
        public static string spouseGender;
        public static string spouseName;
        public static List<string> writefiles = new() { "Error", "TestWord", "TestVillager", "ModToken" };
        public static Dictionary<string, string> modpaths = new() { };
        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            ModEntry.helper = helper;
            Config = helper.ReadConfig<ModConfig>();
            bachelorettesGender = "Female";
            bachelorsGender = "Female";
        }
        public void Dictionaries()
        {
            languagenames.Add("AbigailName", Config.AbigailName);
            languagenames.Add("AbigailNickname", Config.AbigailNickname);
            languagenames.Add("AcornName", Config.AcornName);
            languagenames.Add("AguarName", Config.AguarName);
            languagenames.Add("AlesiaName", Config.AlesiaName);
            languagenames.Add("AlexName", Config.AlexName);
            languagenames.Add("AlissaName", Config.AlissaName);
            languagenames.Add("AndyName", Config.AndyName);
            languagenames.Add("AntonName", Config.AntonName);
            languagenames.Add("AriahName", Config.AriahName);
            languagenames.Add("ApplesName", Config.ApplesName);
            languagenames.Add("BearName", Config.BearName);
            languagenames.Add("BelindaName", Config.BelindaName);
            languagenames.Add("BertName", Config.BertName);
            languagenames.Add("BirdieName", Config.BirdieName);
            languagenames.Add("BlairName", Config.BlairName);
            languagenames.Add("BlissName", Config.BlissName);
            languagenames.Add("BouncerName", Config.BouncerName);
            languagenames.Add("BryleName", Config.BryleName);
            languagenames.Add("CamillaName", Config.CamillaName);
            languagenames.Add("CarmenName", Config.CarmenName);
            languagenames.Add("CarolineName", Config.CarolineName);
            languagenames.Add("ClaireName", Config.ClaireName);
            languagenames.Add("ClintName", Config.ClintName);
            languagenames.Add("CorineName", Config.CorineName);
            languagenames.Add("DaiaName", Config.DaiaName);
            languagenames.Add("DemetriusName", Config.DemetriusName);
            languagenames.Add("DustyName", Config.DustyName);
            languagenames.Add("DwarfName", Config.DwarfName);
            languagenames.Add("ElliottName", Config.ElliottName);
            languagenames.Add("EmilyName", Config.EmilyName);
            languagenames.Add("EvelynName", Config.EvelynName);
            languagenames.Add("EzekielName", Config.EzekielName);
            languagenames.Add("FayeName", Config.FayeName);
            languagenames.Add("FizzName", Config.FizzName);
            languagenames.Add("FlorName", Config.FlorName);
            languagenames.Add("FreddieName", Config.FreddieName);
            languagenames.Add("GeorgeName", Config.GeorgeName);
            languagenames.Add("GilName", Config.GilName);
            languagenames.Add("GuntherName", Config.GuntherName);
            languagenames.Add("GusName", Config.GusName);
            languagenames.Add("HaleyName", Config.HaleyName);
            languagenames.Add("HarveyName", Config.HarveyName);
            languagenames.Add("HelenName", Config.HelenName);
            languagenames.Add("HenchmanName", Config.HenchmanName);
            languagenames.Add("IanName", Config.IanName);
            languagenames.Add("IreneName", Config.IreneName);
            languagenames.Add("IsaacName", Config.IsaacName);
            languagenames.Add("JaduName", Config.JaduName);
            languagenames.Add("JasName", Config.JasName);
            languagenames.Add("JericName", Config.JericName);
            languagenames.Add("JioName", Config.JioName);
            languagenames.Add("JodiName", Config.JodiName);
            languagenames.Add("JuneName", Config.JuneName);
            languagenames.Add("JolyneName", Config.JolyneName);
            languagenames.Add("KeahiName", Config.KeahiName);
            languagenames.Add("KennethName", Config.KennethName);
            languagenames.Add("KentName", Config.KentName);
            languagenames.Add("KiarraName", Config.KiarraName);
            languagenames.Add("KimpoiName", Config.KimpoiName);
            languagenames.Add("KiwiName", Config.KiwiName);
            languagenames.Add("KrobusName", Config.KrobusName);
            languagenames.Add("LanceName", Config.LanceName);
            languagenames.Add("LeahName", Config.LeahName);
            languagenames.Add("LennyName", Config.LennyName);
            languagenames.Add("LeoName", Config.LeoName);
            languagenames.Add("LewisName", Config.LewisName);
            languagenames.Add("LinusName", Config.LinusName);
            languagenames.Add("LolaName", Config.LolaName);
            languagenames.Add("LorenzoName", Config.LorenzoName);
            languagenames.Add("LouieName", Config.LouieName);
            languagenames.Add("MaddieName", Config.MaddieName);
            languagenames.Add("MaiveName", Config.MaiveName);
            languagenames.Add("MalayaName", Config.MalayaName);
            languagenames.Add("MarinerName", Config.MarinerName);
            languagenames.Add("MarlonName", Config.MarlonName);
            languagenames.Add("MarnieName", Config.MarnieName);
            languagenames.Add("MartinName", Config.MartinName);
            languagenames.Add("MaruName", Config.MaruName);
            languagenames.Add("MorganName", Config.MorganName);
            languagenames.Add("MorrisName", Config.MorrisName);
            languagenames.Add("MrQiName", Config.MrQiName);
            languagenames.Add("NaomiName", Config.NaomiName);
            languagenames.Add("OlgaName", Config.OlgaName);
            languagenames.Add("OliviaName", Config.OliviaName);
            languagenames.Add("PaulaName", Config.PaulaName);
            languagenames.Add("PamName", Config.PamName);
            languagenames.Add("PeachesName", Config.PeachesName);
            languagenames.Add("PennyName", Config.PennyName);
            languagenames.Add("PhilipName", Config.PhilipName);
            languagenames.Add("PierreName", Config.PierreName);
            languagenames.Add("PikaName", Config.PikaName);
            languagenames.Add("PipoName", Config.PipoName);
            languagenames.Add("RaeriyalaName", Config.RaeriyalaName);
            languagenames.Add("RazolynName", "Razolyn");
            languagenames.Add("RichardName", Config.RichardName);
            languagenames.Add("RobinName", Config.RobinName);
            languagenames.Add("SamLongname", Config.SamLongname);
            languagenames.Add("SamName", Config.SamName);
            languagenames.Add("SamNickname", Config.SamNickname);
            languagenames.Add("SandyName", Config.SandyName);
            languagenames.Add("SariName", Config.SariName);
            languagenames.Add("ScarlettName", Config.ScarlettName);
            languagenames.Add("SeanName", Config.SeanName);
            languagenames.Add("SebastianName", Config.SebastianName);
            languagenames.Add("SebastianNickname", Config.SebastianNickname);
            languagenames.Add("ShaneName", Config.ShaneName);
            languagenames.Add("ShaniceName", Config.ShaniceName);
            languagenames.Add("ShiroName", Config.ShiroName);
            languagenames.Add("SnailName", Config.SnailName);
            languagenames.Add("SonnyName", Config.SonnyName);
            languagenames.Add("SophiaName", Config.SophiaName);
            languagenames.Add("SusanName", Config.SusanName);
            languagenames.Add("TortsName", Config.TortsName);
            languagenames.Add("TrinnieName", Config.TrinnieName);
            languagenames.Add("UndreyaName", Config.UndreyaName);
            languagenames.Add("VeronicaName", Config.VeronicaName);
            languagenames.Add("VictorName", Config.VictorName);
            languagenames.Add("VincentName", Config.VincentName);
            languagenames.Add("VincentNickname", Config.VincentNickname);
            languagenames.Add("WelwickName", Config.WelwickName);
            languagenames.Add("WillyName", Config.WillyName);
            languagenames.Add("WizardFirstname", Config.WizardFirstname);
            languagenames.Add("WizardName", Config.WizardName);
            languagenames.Add("WizardNickname", Config.WizardNickname);
            languagenames.Add("YsabelleName", Config.YsabelleName);
            languagenames.Add("YuumaName", Config.YuumaName);
            languagenames.Add("ZayneName", Config.ZayneName);
            Dictionary<string, string> _villagers = new()
            {
                 { "AbigailGender", char.ToUpper(Config.AbigailGender[0]) + Config.AbigailGender[1..].ToLower() }, { "AbigailMod", "SV" }, { "AbigailName", Config.AbigailName }, { "AbigailNickname", Config.AbigailNickname }, { "AbigailPortrait", Config.AbigailPortrait }, { "AbigailSprite", Config.AbigailSprite }, { "AbigailVanillaGender", "Female" }, { "AbigailVanillaName", "" }, { "AbigailVanillaNickname", "" }, { "AbigailGenderbentName", "" }, { "AbigailGenderbentNickname", "" }, { "AbigailHasMultilanguageName", "Yes" },
                 { "AcornGender", char.ToUpper(Config.AcornGender[0]) + Config.AcornGender[1..].ToLower() }, { "AcornMod", "RSV" }, { "AcornName", Config.AcornName }, { "AcornPortrait", Config.AcornPortrait }, { "AcornSprite", Config.AcornSprite }, { "AcornVanillaGender", "Male" }, { "AcornVanillaName", "" }, { "AcornGenderbentName", "" }, { "AcornHasMultilanguageName", "Yes" },
                 { "AguarGender", char.ToUpper(Config.AguarGender[0]) + Config.AguarGender[1..].ToLower() }, { "AguarMod", "RSV" }, { "AguarName", Config.AguarName }, { "AguarPortrait", Config.AguarPortrait }, { "AguarSprite", Config.AguarSprite }, { "AguarVanillaGender", "Male" }, { "AguarVanillaName", "" }, { "AguarGenderbentName", "" }, { "AguarHasMultilanguageName", "Yes" },
                 { "AlesiaGender", char.ToUpper(Config.AlesiaGender[0]) + Config.AlesiaGender[1..].ToLower() }, { "AlesiaMod", "SVE" }, { "AlesiaName", Config.AlesiaName }, { "AlesiaPortrait", Config.AlesiaPortrait }, { "AlesiaSprite", Config.AlesiaSprite }, { "AlesiaVanillaGender", "Female" }, { "AlesiaVanillaName", "" }, { "AlesiaGenderbentName", "" }, { "AlesiaHasMultilanguageName", "Yes" },
                 { "AlexGender", char.ToUpper(Config.AlexGender[0]) + Config.AlexGender[1..].ToLower() }, { "AlexMod", "SV" }, { "AlexName", Config.AlexName }, { "AlexPortrait", Config.AlexPortrait }, { "AlexSprite", Config.AlexSprite }, { "AlexVanillaGender", "Male" }, { "AlexVanillaName", "" }, { "AlexGenderbentName", "" }, { "AlexHasMultilanguageName", "Yes" },
                 { "AlissaGender", char.ToUpper(Config.AlissaGender[0]) + Config.AlissaGender[1..].ToLower() }, { "AlissaMod", "RSV" }, { "AlissaName", Config.AlissaName }, { "AlissaPortrait", Config.AlissaPortrait }, { "AlissaSprite", Config.AlissaSprite }, { "AlissaVanillaGender", "Female" }, { "AlissaVanillaName", "" }, { "AlissaGenderbentName", "" }, { "AlissaHasMultilanguageName", "Yes" },
                 { "AndyGender", char.ToUpper(Config.AndyGender[0]) + Config.AndyGender[1..].ToLower() }, { "AndyMod", "SVE" }, { "AndyName", Config.AndyName }, { "AndyPortrait", Config.AndyPortrait }, { "AndySprite", Config.AndySprite }, { "AndyVanillaGender", "Male" }, { "AndyVanillaName", "" }, { "AndyGenderbentName", "" }, { "AndyHasMultilanguageName", "Yes" },
                 { "AntonGender", char.ToUpper(Config.AntonGender[0]) + Config.AntonGender[1..].ToLower() }, { "AntonMod", "RSV" }, { "AntonName", Config.AntonName }, { "AntonPortrait", Config.AntonPortrait }, { "AntonSprite", Config.AntonSprite }, { "AntonVanillaGender", "Male" }, { "AntonVanillaName", "" }, { "AntonGenderbentName", "" }, { "AntonHasMultilanguageName", "Yes" },
                 { "ApplesGender", char.ToUpper(Config.ApplesGender[0]) + Config.ApplesGender[1..].ToLower() }, { "ApplesMod", "SVE" }, { "ApplesName", Config.ApplesName }, { "ApplesPortrait", Config.ApplesPortrait }, { "ApplesSprite", Config.ApplesSprite }, { "ApplesVanillaGender", "Female" }, { "ApplesVanillaName", "" }, { "ApplesGenderbentName", "" }, { "ApplesHasMultilanguageName", "Yes" },
                 { "AriahGender", char.ToUpper(Config.AriahGender[0]) + Config.AriahGender[1..].ToLower() }, { "AriahMod", "RSV" }, { "AriahName", Config.AriahName }, { "AriahPortrait", Config.AriahPortrait }, { "AriahSprite", Config.AriahSprite }, { "AriahVanillaGender", "Female" }, { "AriahVanillaName", "" }, { "AriahGenderbentName", "" }, { "AriahHasMultilanguageName", "Yes" },
                 { "BachelorettesGender", bachelorettesGender },
                 { "BachelorsGender", bachelorsGender },
                 { "BearGender", char.ToUpper(Config.BearGender[0]) + Config.BearGender[1..].ToLower() }, { "BearMod", "SV" }, { "BearName", Config.BearName }, { "BearPortrait", Config.BearPortrait }, { "BearSprite", Config.BearSprite }, { "BearVanillaGender", "Male" }, { "BearVanillaName", "" }, { "BearGenderbentName", "" }, { "BearHasMultilanguageName", "Yes" },
                 { "BelindaGender", char.ToUpper(Config.BelindaGender[0]) + Config.BelindaGender[1..].ToLower() }, { "BelindaMod", "RSV" }, { "BelindaName", Config.BelindaName }, { "BelindaPortrait", Config.BelindaPortrait }, { "BelindaSprite", Config.BelindaSprite }, { "BelindaVanillaGender", "Female" }, { "BelindaVanillaName", "" }, { "BelindaGenderbentName", "" }, { "BelindaHasMultilanguageName", "Yes" },
                 { "BertGender", char.ToUpper(Config.BertGender[0]) + Config.BertGender[1..].ToLower() }, { "BertMod", "RSV" }, { "BertName", Config.BertName }, { "BertPortrait", Config.BertPortrait }, { "BertSprite", Config.BertSprite }, { "BertVanillaGender", "Male" }, { "BertVanillaName", "" }, { "BertGenderbentName", "" }, { "BertHasMultilanguageName", "Yes" },
                 { "BirdieGender", char.ToUpper(Config.BirdieGender[0]) + Config.BirdieGender[1..].ToLower() }, { "BirdieMod", "SV" }, { "BirdieName", Config.BirdieName }, { "BirdiePortrait", Config.BirdiePortrait }, { "BirdieSprite", Config.BirdieSprite }, { "BirdieVanillaGender", "Female" }, { "BirdieVanillaName", "" }, { "BirdieGenderbentName", "" }, { "BirdieHasMultilanguageName", "Yes" },
                 { "BlairGender", char.ToUpper(Config.BlairGender[0]) + Config.BlairGender[1..].ToLower() }, { "BlairMod", "RSV" }, { "BlairName", Config.BlairName }, { "BlairPortrait", Config.BlairPortrait }, { "BlairSprite", Config.BlairSprite }, { "BlairVanillaGender", "Female" }, { "BlairVanillaName", "" }, { "BlairGenderbentName", "" }, { "BlairHasMultilanguageName", "Yes" },
                 { "BlissGender", char.ToUpper(Config.BlissGender[0]) + Config.BlissGender[1..].ToLower() }, { "BlissMod", "RSV" }, { "BlissName", Config.BlissName }, { "BlissPortrait", Config.BlissPortrait }, { "BlissSprite", Config.BlissSprite }, { "BlissVanillaGender", "Female" }, { "BlissVanillaName", "" }, { "BlissGenderbentName", "" }, { "BlissHasMultilanguageName", "Yes" },
                 { "BouncerGender", char.ToUpper(Config.BouncerGender[0]) + Config.BouncerGender[1..].ToLower() }, { "BouncerMod", "SV" }, { "BouncerName", Config.BouncerName }, { "BouncerPortrait", Config.BouncerPortrait }, { "BouncerSprite", Config.BouncerSprite }, { "BouncerVanillaGender", "Male" }, { "BouncerVanillaName", "" }, { "BouncerGenderbentName", "" }, { "BouncerHasMultilanguageName", "Yes" },
                 { "BryleGender", char.ToUpper(Config.BryleGender[0]) + Config.BryleGender[1..].ToLower() }, { "BryleMod", "RSV" }, { "BryleName", Config.BryleName }, { "BrylePortrait", Config.BrylePortrait }, { "BryleSprite", Config.BryleSprite }, { "BryleVanillaGender", "Male" }, { "BryleVanillaName", "" }, { "BryleGenderbentName", "" }, { "BryleHasMultilanguageName", "Yes" },
                 { "CamillaGender", char.ToUpper(Config.CamillaGender[0]) + Config.CamillaGender[1..].ToLower() }, { "CamillaMod", "SVE" }, { "CamillaName", Config.CamillaName }, { "CamillaPortrait", Config.CamillaPortrait }, { "CamillaSprite", Config.CamillaSprite }, { "CamillaVanillaGender", "Female" }, { "CamillaVanillaName", "" }, { "CamillaGenderbentName", "" }, { "CamillaHasMultilanguageName", "Yes" },
                 { "CarmenGender", char.ToUpper(Config.CarmenGender[0]) + Config.CarmenGender[1..].ToLower() }, { "CarmenMod", "SVE" }, { "CarmenName", Config.CarmenName }, { "CarmenPortrait", Config.CarmenPortrait }, { "CarmenSprite", Config.CarmenSprite }, { "CarmenVanillaGender", "Female" }, { "CarmenVanillaName", "" }, { "CarmenGenderbentName", "" }, { "CarmenHasMultilanguageName", "Yes" },
                 { "CarolineGender", char.ToUpper(Config.CarolineGender[0]) + Config.CarolineGender[1..].ToLower() }, { "CarolineMod", "SV" }, { "CarolineName", Config.CarolineName }, { "CarolinePortrait", Config.CarolinePortrait }, { "CarolineSprite", Config.CarolineSprite }, { "CarolineVanillaGender", "Female" }, { "CarolineVanillaName", "" }, { "CarolineGenderbentName", "" }, { "CarolineHasMultilanguageName", "Yes" },
                 { "ClaireGender", char.ToUpper(Config.ClaireGender[0]) + Config.ClaireGender[1..].ToLower() }, { "ClaireMod", "SVE" }, { "ClaireName", Config.ClaireName }, { "ClairePortrait", Config.ClairePortrait }, { "ClaireSprite", Config.ClaireSprite }, { "ClaireVanillaGender", "Female" }, { "ClaireVanillaName", "" }, { "ClaireGenderbentName", "" }, { "ClaireHasMultilanguageName", "Yes" },
                 { "ClintGender", char.ToUpper(Config.ClintGender[0]) + Config.ClintGender[1..].ToLower() }, { "ClintMod", "SV" }, { "ClintName", Config.ClintName }, { "ClintPortrait", Config.ClintPortrait }, { "ClintSprite", Config.ClintSprite }, { "ClintVanillaGender", "Male" }, { "ClintVanillaName", "" }, { "ClintGenderbentName", "" }, { "ClintHasMultilanguageName", "Yes" },
                 { "CorineGender", char.ToUpper(Config.CorineGender[0]) + Config.CorineGender[1..].ToLower() }, { "CorineMod", "RSV" }, { "CorineName", Config.CorineName }, { "CorinePortrait", Config.CorinePortrait }, { "CorineSprite", Config.CorineSprite }, { "CorineVanillaGender", "Female" }, { "CorineVanillaName", "" }, { "CorineGenderbentName", "" }, { "CorineHasMultilanguageName", "Yes" },
                 { "DaiaGender", char.ToUpper(Config.DaiaGender[0]) + Config.DaiaGender[1..].ToLower() }, { "DaiaMod", "RSV" }, { "DaiaName", Config.DaiaName }, { "DaiaPortrait", Config.DaiaPortrait }, { "DaiaSprite", Config.DaiaSprite }, { "DaiaVanillaGender", "Female" }, { "DaiaVanillaName", "" }, { "DaiaGenderbentName", "" }, { "DaiaHasMultilanguageName", "Yes" },
                 { "DemetriusGender", char.ToUpper(Config.DemetriusGender[0]) + Config.DemetriusGender[1..].ToLower() }, { "DemetriusMod", "SV" }, { "DemetriusName", Config.DemetriusName }, { "DemetriusPortrait", Config.DemetriusPortrait }, { "DemetriusSprite", Config.DemetriusSprite }, { "DemetriusVanillaGender", "Male" }, { "DemetriusVanillaName", "" }, { "DemetriusGenderbentName", "" }, { "DemetriusHasMultilanguageName", "Yes" },
                 { "DustyGender", char.ToUpper(Config.DustyGender[0]) + Config.DustyGender[1..].ToLower() }, { "DustyMod", "SVE" }, { "DustyName", Config.DustyName }, { "DustyPortrait", Config.DustyPortrait }, { "DustySprite", Config.DustySprite }, { "DustyVanillaGender", "Male" }, { "DustyVanillaName", "" }, { "DustyGenderbentName", "" }, { "DustyHasMultilanguageName", "Yes" },
                 { "DwarfGender", char.ToUpper(Config.DwarfGender[0]) + Config.DwarfGender[1..].ToLower() }, { "DwarfMod", "SV" }, { "DwarfName", Config.DwarfName }, { "DwarfPortrait", Config.DwarfPortrait }, { "DwarfSprite", Config.DwarfSprite }, { "DwarfVanillaGender", "Male" }, { "DwarfVanillaName", "" }, { "DwarfGenderbentName", "" }, { "DwarfHasMultilanguageName", "Yes" },
                 { "ElliottGender", char.ToUpper(Config.ElliottGender[0]) + Config.ElliottGender[1..].ToLower() }, { "ElliottMod", "SV" }, { "ElliottName", Config.ElliottName }, { "ElliottPortrait", Config.ElliottPortrait }, { "ElliottSprite", Config.ElliottSprite }, { "ElliottVanillaGender", "Male" }, { "ElliottVanillaName", "" }, { "ElliottGenderbentName", "" }, { "ElliottHasMultilanguageName", "Yes" },
                 { "EmilyGender", char.ToUpper(Config.EmilyGender[0]) + Config.EmilyGender[1..].ToLower() }, { "EmilyMod", "SV" }, { "EmilyName", Config.EmilyName }, { "EmilyPortrait", Config.EmilyPortrait }, { "EmilySprite", Config.EmilySprite }, { "EmilyVanillaGender", "Female" }, { "EmilyVanillaName", "" }, { "EmilyGenderbentName", "" }, { "EmilyHasMultilanguageName", "Yes" },
                 { "EvelynGender", char.ToUpper(Config.EvelynGender[0]) + Config.EvelynGender[1..].ToLower() }, { "EvelynMod", "SV" }, { "EvelynName", Config.EvelynName }, { "EvelynPortrait", Config.EvelynPortrait }, { "EvelynSprite", Config.EvelynSprite }, { "EvelynVanillaGender", "Female" }, { "EvelynVanillaName", "" }, { "EvelynGenderbentName", "" }, { "EvelynHasMultilanguageName", "Yes" },
                 { "EzekielGender", char.ToUpper(Config.EzekielGender[0]) + Config.EzekielGender[1..].ToLower() }, { "EzekielMod", "RSV" }, { "EzekielName", Config.EzekielName }, { "EzekielPortrait", Config.EzekielPortrait }, { "EzekielSprite", Config.EzekielSprite }, { "EzekielVanillaGender", "Male" }, { "EzekielVanillaName", "" }, { "EzekielGenderbentName", "" }, { "EzekielHasMultilanguageName", "Yes" },
                 { "FayeGender", char.ToUpper(Config.FayeGender[0]) + Config.FayeGender[1..].ToLower() }, { "FayeMod", "RSV" }, { "FayeName", Config.FayeName }, { "FayePortrait", Config.FayePortrait }, { "FayeSprite", Config.FayeSprite }, { "FayeVanillaGender", "Female" }, { "FayeVanillaName", "" }, { "FayeGenderbentName", "" }, { "FayeHasMultilanguageName", "Yes" },
                 { "FizzGender", char.ToUpper(Config.FizzGender[0]) + Config.FizzGender[1..].ToLower() }, { "FizzMod", "SV" }, { "FizzName", Config.FizzName }, { "FizzPortrait", Config.FizzPortrait }, { "FizzSprite", Config.FizzSprite }, { "FizzVanillaGender", "Male" }, { "FizzVanillaName", "" }, { "FizzGenderbentName", "" }, { "FizzHasMultilanguageName", "Yes" },
                 { "FlorGender", char.ToUpper(Config.FlorGender[0]) + Config.FlorGender[1..].ToLower() }, { "FlorMod", "RSV" }, { "FlorName", Config.FlorName }, { "FlorPortrait", Config.FlorPortrait }, { "FlorSprite", Config.FlorSprite }, { "FlorVanillaGender", "Female" }, { "FlorVanillaName", "" }, { "FlorGenderbentName", "" }, { "FlorHasMultilanguageName", "Yes" },
                 { "FreddieGender", char.ToUpper(Config.FreddieGender[0]) + Config.FreddieGender[1..].ToLower() }, { "FreddieMod", "RSV" }, { "FreddieName", Config.FreddieName }, { "FreddiePortrait", Config.FreddiePortrait }, { "FreddieSprite", Config.FreddieSprite }, { "FreddieVanillaGender", "Male" }, { "FreddieVanillaName", "" }, { "FreddieGenderbentName", "" }, { "FreddieHasMultilanguageName", "Yes" },
                 { "GeorgeGender", char.ToUpper(Config.GeorgeGender[0]) + Config.GeorgeGender[1..].ToLower() }, { "GeorgeMod", "SV" }, { "GeorgeName", Config.GeorgeName }, { "GeorgePortrait", Config.GeorgePortrait }, { "GeorgeSprite", Config.GeorgeSprite }, { "GeorgeVanillaGender", "Male" }, { "GeorgeVanillaName", "" }, { "GeorgeGenderbentName", "" }, { "GeorgeHasMultilanguageName", "Yes" },
                 { "GilGender", char.ToUpper(Config.GilGender[0]) + Config.GilGender[1..].ToLower() }, { "GilMod", "SV" }, { "GilName", Config.GilName }, { "GilPortrait", Config.GilPortrait }, { "GilSprite", Config.GilSprite }, { "GilVanillaGender", "Male" }, { "GilVanillaName", "" }, { "GilGenderbentName", "" }, { "GilHasMultilanguageName", "Yes" },
                 { "GilSpriteGender", char.ToUpper(Config.GilGender[0]) + Config.GilGender[1..].ToLower() }, { "GilSpriteMod", "SVE" }, { "GilSpriteName", Config.GilName }, { "GilSpritePortrait", Config.GilPortrait }, { "GilSpriteSprite", Config.GilSprite }, { "GilSpriteVanillaGender", "Male" }, { "GilSpriteVanillaName", "Gil" }, { "GilSpriteGenderbentName", "Gilda" }, { "GilSpriteHasMultilanguageName", "No" },
                 { "GovernorGender", char.ToUpper(Config.GovernorGender[0]) + Config.GovernorGender[1..].ToLower() }, { "GovernorMod", "SV" }, { "GovernorPortrait", Config.GovernorPortrait }, { "GovernorSprite", Config.GovernorSprite }, { "GovernorVanillaGender", "Male" }, { "GovernorHasMultilanguageName", "No" },
                 { "GrandpaGender", char.ToUpper(Config.GrandpaGender[0]) + Config.GrandpaGender[1..].ToLower() }, { "GrandpaMod", "SV" }, { "GrandpaPortrait", Config.GrandpaPortrait }, { "GrandpaSprite", Config.GrandpaSprite }, { "GrandpaVanillaGender", "Male" }, { "GrandpaHasMultilanguageName", "No" },
                 { "GuntherGender", char.ToUpper(Config.GuntherGender[0]) + Config.GuntherGender[1..].ToLower() }, { "GuntherMod", "SV" }, { "GuntherName", Config.GuntherName }, { "GuntherPortrait", Config.GuntherPortrait }, { "GuntherSprite", Config.GuntherSprite }, { "GuntherVanillaGender", "Male" }, { "GuntherVanillaName", "" }, { "GuntherGenderbentName", "" }, { "GuntherHasMultilanguageName", "Yes" },
                 { "GuntherSilvianGender", char.ToUpper(Config.GuntherGender[0]) + Config.GuntherGender[1..].ToLower() }, { "GuntherSilvianMod", "SVE" }, { "GuntherSilvianName", Config.GuntherName }, { "GuntherSilvianPortrait", Config.GuntherPortrait }, { "GuntherSilvianSprite", Config.GuntherSprite }, { "GuntherSilvianVanillaGender", "Male" }, { "GuntherSilvianVanillaName", "GuntherSilvian" }, { "GuntherSilvianGenderbentName", "GundaSilvian" }, { "GuntherSilvianHasMultilanguageName", "No" },
                 { "GusGender", char.ToUpper(Config.GusGender[0]) + Config.GusGender[1..].ToLower() }, { "GusMod", "SV" }, { "GusName", Config.GusName }, { "GusPortrait", Config.GusPortrait }, { "GusSprite", Config.GusSprite }, { "GusVanillaGender", "Male" }, { "GusVanillaName", "" }, { "GusGenderbentName", "" }, { "GusHasMultilanguageName", "Yes" },
                 { "HaleyGender", char.ToUpper(Config.HaleyGender[0]) + Config.HaleyGender[1..].ToLower() }, { "HaleyMod", "SV" }, { "HaleyName", Config.HaleyName }, { "HaleyPortrait", Config.HaleyPortrait }, { "HaleySprite", Config.HaleySprite }, { "HaleyVanillaGender", "Female" }, { "HaleyVanillaName", "" }, { "HaleyGenderbentName", "" }, { "HaleyHasMultilanguageName", "Yes" },
                 { "HarveyGender", char.ToUpper(Config.HarveyGender[0]) + Config.HarveyGender[1..].ToLower() }, { "HarveyMod", "SV" }, { "HarveyName", Config.HarveyName }, { "HarveyPortrait", Config.HarveyPortrait }, { "HarveySprite", Config.HarveySprite }, { "HarveyVanillaGender", "Male" }, { "HarveyVanillaName", "" }, { "HarveyGenderbentName", "" }, { "HarveyHasMultilanguageName", "Yes" },
                 { "HelenGender", char.ToUpper(Config.HelenGender[0]) + Config.HelenGender[1..].ToLower() }, { "HelenMod", "RSV" }, { "HelenName", Config.HelenName }, { "HelenPortrait", Config.HelenPortrait }, { "HelenSprite", Config.HelenSprite }, { "HelenVanillaGender", "Female" }, { "HelenVanillaName", "" }, { "HelenGenderbentName", "" }, { "HelenHasMultilanguageName", "Yes" },
                 { "HenchmanGender", char.ToUpper(Config.HenchmanGender[0]) + Config.HenchmanGender[1..].ToLower() }, { "HenchmanMod", "SV" }, { "HenchmanName", Config.HenchmanName }, { "HenchmanPortrait", Config.HenchmanPortrait }, { "HenchmanSprite", Config.HenchmanSprite }, { "HenchmanVanillaGender", "Male" }, { "HenchmanVanillaName", "" }, { "HenchmanGenderbentName", "" }, { "HenchmanHasMultilanguageName", "Yes" },
                 { "IanGender", char.ToUpper(Config.IanGender[0]) + Config.IanGender[1..].ToLower() }, { "IanMod", "RSV" }, { "IanName", Config.IanName }, { "IanPortrait", Config.IanPortrait }, { "IanSprite", Config.IanSprite }, { "IanVanillaGender", "Male" }, { "IanVanillaName", "" }, { "IanGenderbentName", "" }, { "IanHasMultilanguageName", "Yes" },
                 { "IreneGender", char.ToUpper(Config.IreneGender[0]) + Config.IreneGender[1..].ToLower() }, { "IreneMod", "RSV" }, { "IreneName", Config.IreneName }, { "IrenePortrait", Config.IrenePortrait }, { "IreneSprite", Config.IreneSprite }, { "IreneVanillaGender", "Female" }, { "IreneVanillaName", "" }, { "IreneGenderbentName", "" }, { "IreneHasMultilanguageName", "Yes" },
                 { "IsaacGender", char.ToUpper(Config.IsaacGender[0]) + Config.IsaacGender[1..].ToLower() }, { "IsaacMod", "SVE" }, { "IsaacName", Config.IsaacName }, { "IsaacPortrait", Config.IsaacPortrait }, { "IsaacSprite", Config.IsaacSprite }, { "IsaacVanillaGender", "Male" }, { "IsaacVanillaName", "" }, { "IsaacGenderbentName", "" }, { "IsaacHasMultilanguageName", "Yes" },
                 { "JaduGender", char.ToUpper(Config.JaduGender[0]) + Config.JaduGender[1..].ToLower() }, { "JaduMod", "SVE" }, { "JaduName", Config.JaduName }, { "JaduPortrait", Config.JaduPortrait }, { "JaduSprite", Config.JaduSprite }, { "JaduVanillaGender", "Male" }, { "JaduVanillaName", "" }, { "JaduGenderbentName", "" }, { "JaduHasMultilanguageName", "Yes" },
                 { "JasGender", char.ToUpper(Config.JasGender[0]) + Config.JasGender[1..].ToLower() }, { "JasMod", "SV" }, { "JasName", Config.JasName }, { "JasPortrait", Config.JasPortrait }, { "JasSprite", Config.JasSprite }, { "JasVanillaGender", "Female" }, { "JasVanillaName", "" }, { "JasGenderbentName", "" }, { "JasHasMultilanguageName", "Yes" },
                 { "JericGender", char.ToUpper(Config.JericGender[0]) + Config.JericGender[1..].ToLower() }, { "JericMod", "RSV" }, { "JericName", Config.JericName }, { "JericPortrait", Config.JericPortrait }, { "JericSprite", Config.JericSprite }, { "JericVanillaGender", "Male" }, { "JericVanillaName", "" }, { "JericGenderbentName", "" }, { "JericHasMultilanguageName", "Yes" },
                 { "JioGender", char.ToUpper(Config.JioGender[0]) + Config.JioGender[1..].ToLower() }, { "JioMod", "RSV" }, { "JioName", Config.JioName }, { "JioPortrait", Config.JioPortrait }, { "JioSprite", Config.JioSprite }, { "JioVanillaGender", "Male" }, { "JioVanillaName", "" }, { "JioGenderbentName", "" }, { "JioHasMultilanguageName", "Yes" },
                 { "JodiGender", char.ToUpper(Config.JodiGender[0]) + Config.JodiGender[1..].ToLower() }, { "JodiMod", "SV" }, { "JodiName", Config.JodiName }, { "JodiPortrait", Config.JodiPortrait }, { "JodiSprite", Config.JodiSprite }, { "JodiVanillaGender", "Female" }, { "JodiVanillaName", "" }, { "JodiGenderbentName", "" }, { "JodiHasMultilanguageName", "Yes" },
                 { "JuneGender", char.ToUpper(Config.JuneGender[0]) + Config.JuneGender[1..].ToLower() }, { "JuneMod", "RSV" }, { "JuneName", Config.JuneName }, { "JunePortrait", Config.JunePortrait }, { "JuneSprite", Config.JuneSprite }, { "JuneVanillaGender", "Male" }, { "JuneVanillaName", "" }, { "JuneGenderbentName", "" }, { "JuneHasMultilanguageName", "Yes" },
                 { "JolyneGender", char.ToUpper(Config.JolyneGender[0]) + Config.JolyneGender[1..].ToLower() }, { "JolyneMod", "SVE" }, { "JolyneName", Config.JolyneName }, { "JolynePortrait", Config.JolynePortrait }, { "JolyneSprite", Config.JolyneSprite }, { "JolyneVanillaGender", "Female" }, { "JolyneVanillaName", "" }, { "JolyneGenderbentName", "" }, { "JolyneHasMultilanguageName", "Yes" },
                 { "KeahiGender", char.ToUpper(Config.KeahiGender[0]) + Config.KeahiGender[1..].ToLower() }, { "KeahiMod", "RSV" }, { "KeahiName", Config.KeahiName }, { "KeahiPortrait", Config.KeahiPortrait }, { "KeahiSprite", Config.KeahiSprite }, { "KeahiVanillaGender", "Male" }, { "KeahiVanillaName", "" }, { "KeahiGenderbentName", "" }, { "KeahiHasMultilanguageName", "Yes" },
                 { "KennethGender", char.ToUpper(Config.KennethGender[0]) + Config.KennethGender[1..].ToLower() }, { "KennethMod", "RSV" }, { "KennethName", Config.KennethName }, { "KennethPortrait", Config.KennethPortrait }, { "KennethSprite", Config.KennethSprite }, { "KennethVanillaGender", "Male" }, { "KennethVanillaName", "" }, { "KennethGenderbentName", "" }, { "KennethHasMultilanguageName", "Yes" },
                 { "KentGender", char.ToUpper(Config.KentGender[0]) + Config.KentGender[1..].ToLower() }, { "KentMod", "SV" }, { "KentName", Config.KentName }, { "KentPortrait", Config.KentPortrait }, { "KentSprite", Config.KentSprite }, { "KentVanillaGender", "Male" }, { "KentVanillaName", "" }, { "KentGenderbentName", "" }, { "KentHasMultilanguageName", "Yes" },
                 { "KiarraGender", char.ToUpper(Config.KiarraGender[0]) + Config.KiarraGender[1..].ToLower() }, { "KiarraMod", "RSV" }, { "KiarraName", Config.KiarraName }, { "KiarraPortrait", Config.KiarraPortrait }, { "KiarraSprite", Config.KiarraSprite }, { "KiarraVanillaGender", "Female" }, { "KiarraVanillaName", "" }, { "KiarraGenderbentName", "" }, { "KiarraHasMultilanguageName", "Yes" },
                 { "KimpoiGender", char.ToUpper(Config.KimpoiGender[0]) + Config.KimpoiGender[1..].ToLower() }, { "KimpoiMod", "RSV" }, { "KimpoiName", Config.KimpoiName }, { "KimpoiPortrait", Config.KimpoiPortrait }, { "KimpoiSprite", Config.KimpoiSprite }, { "KimpoiVanillaGender", "Male" }, { "KimpoiVanillaName", "" }, { "KimpoiGenderbentName", "" }, { "KimpoiHasMultilanguageName", "Yes" },
                 { "KiwiGender", char.ToUpper(Config.KiwiGender[0]) + Config.KiwiGender[1..].ToLower() }, { "KiwiMod", "RSV" }, { "KiwiName", Config.KiwiName }, { "KiwiPortrait", Config.KiwiPortrait }, { "KiwiSprite", Config.KiwiSprite }, { "KiwiVanillaGender", "Female" }, { "KiwiVanillaName", "" }, { "KiwiGenderbentName", "" }, { "KiwiHasMultilanguageName", "Yes" },
                 { "KrobusGender", char.ToUpper(Config.KrobusGender[0]) + Config.KrobusGender[1..].ToLower() }, { "KrobusMod", "SV" }, { "KrobusName", Config.KrobusName }, { "KrobusPortrait", Config.KrobusPortrait }, { "KrobusSprite", Config.KrobusSprite }, { "KrobusVanillaGender", "Male" }, { "KrobusVanillaName", "" }, { "KrobusGenderbentName", "" }, { "KrobusHasMultilanguageName", "Yes" },
                 { "LanceGender", char.ToUpper(Config.LanceGender[0]) + Config.LanceGender[1..].ToLower() }, { "LanceMod", "SVE" }, { "LanceName", Config.LanceName }, { "LancePortrait", Config.LancePortrait }, { "LanceSprite", Config.LanceSprite }, { "LanceVanillaGender", "Male" }, { "LanceVanillaName", "" }, { "LanceGenderbentName", "" }, { "LanceHasMultilanguageName", "Yes" },
                 { "LeahGender", char.ToUpper(Config.LeahGender[0]) + Config.LeahGender[1..].ToLower() }, { "LeahMod", "SV" }, { "LeahName", Config.LeahName }, { "LeahPortrait", Config.LeahPortrait }, { "LeahSprite", Config.LeahSprite }, { "LeahVanillaGender", "Female" }, { "LeahVanillaName", "" }, { "LeahGenderbentName", "" }, { "LeahHasMultilanguageName", "Yes" },
                 { "LennyGender", char.ToUpper(Config.LennyGender[0]) + Config.LennyGender[1..].ToLower() }, { "LennyMod", "RSV" }, { "LennyName", Config.LennyName }, { "LennyPortrait", Config.LennyPortrait }, { "LennySprite", Config.LennySprite }, { "LennyVanillaGender", "Female" }, { "LennyVanillaName", "" }, { "LennyGenderbentName", "" }, { "LennyHasMultilanguageName", "Yes" },
                 { "LeoGender", char.ToUpper(Config.LeoGender[0]) + Config.LeoGender[1..].ToLower() }, { "LeoMod", "SV" }, { "LeoName", Config.LeoName }, { "LeoPortrait", Config.LeoPortrait }, { "LeoSprite", Config.LeoSprite }, { "LeoVanillaGender", "Male" }, { "LeoVanillaName", "" }, { "LeoGenderbentName", "" }, { "LeoHasMultilanguageName", "Yes" },
                 { "LewisGender", char.ToUpper(Config.LewisGender[0]) + Config.LewisGender[1..].ToLower() }, { "LewisMod", "SV" }, { "LewisName", Config.LewisName }, { "LewisPortrait", Config.LewisPortrait }, { "LewisSprite", Config.LewisSprite }, { "LewisVanillaGender", "Male" }, { "LewisVanillaName", "" }, { "LewisGenderbentName", "" }, { "LewisHasMultilanguageName", "Yes" },
                 { "LinusGender", char.ToUpper(Config.LinusGender[0]) + Config.LinusGender[1..].ToLower() }, { "LinusMod", "SV" }, { "LinusName", Config.LinusName }, { "LinusPortrait", Config.LinusPortrait }, { "LinusSprite", Config.LinusSprite }, { "LinusVanillaGender", "Male" }, { "LinusVanillaName", "" }, { "LinusGenderbentName", "" }, { "LinusHasMultilanguageName", "Yes" },
                 { "LolaGender", char.ToUpper(Config.LolaGender[0]) + Config.LolaGender[1..].ToLower() }, { "LolaMod", "RSV" }, { "LolaName", Config.LolaName }, { "LolaPortrait", Config.LolaPortrait }, { "LolaSprite", Config.LolaSprite }, { "LolaVanillaGender", "Female" }, { "LolaVanillaName", "" }, { "LolaGenderbentName", "" }, { "LolaHasMultilanguageName", "Yes" },
                 { "LorenzoGender", char.ToUpper(Config.LorenzoGender[0]) + Config.LorenzoGender[1..].ToLower() }, { "LorenzoMod", "RSV" }, { "LorenzoName", Config.LorenzoName }, { "LorenzoPortrait", Config.LorenzoPortrait }, { "LorenzoSprite", Config.LorenzoSprite }, { "LorenzoVanillaGender", "Male" }, { "LorenzoVanillaName", "" }, { "LorenzoGenderbentName", "" }, { "LorenzoHasMultilanguageName", "Yes" },
                 { "LouieGender", char.ToUpper(Config.LouieGender[0]) + Config.LouieGender[1..].ToLower() }, { "LouieMod", "RSV" }, { "LouieName", Config.LouieName }, { "LouiePortrait", Config.LouiePortrait }, { "LouieSprite", Config.LouieSprite }, { "LouieVanillaGender", "Male" }, { "LouieVanillaName", "" }, { "LouieGenderbentName", "" }, { "LouieHasMultilanguageName", "Yes" },
                 { "MaddieGender", char.ToUpper(Config.MaddieGender[0]) + Config.MaddieGender[1..].ToLower() }, { "MaddieMod", "RSV" }, { "MaddieName", Config.MaddieName }, { "MaddiePortrait", Config.MaddiePortrait }, { "MaddieSprite", Config.MaddieSprite }, { "MaddieVanillaGender", "Female" }, { "MaddieVanillaName", "" }, { "MaddieGenderbentName", "" }, { "MaddieHasMultilanguageName", "Yes" },
                 { "MaiveGender", char.ToUpper(Config.MaiveGender[0]) + Config.MaiveGender[1..].ToLower() }, { "MaiveMod", "RSV" }, { "MaiveName", Config.MaiveName }, { "MaivePortrait", Config.MaivePortrait }, { "MaiveSprite", Config.MaiveSprite }, { "MaiveVanillaGender", "Female" }, { "MaiveVanillaName", "" }, { "MaiveGenderbentName", "" }, { "MaiveHasMultilanguageName", "Yes" },
                 { "MagnusGender", char.ToUpper(Config.WizardGender[0]) + Config.WizardGender[1..].ToLower() }, { "MagnusMod", "SVE" }, { "MagnusFirstname", Config.WizardFirstname }, { "MagnusName", Config.WizardName }, { "MagnusNickname", Config.WizardNickname }, { "MagnusPortrait", Config.WizardPortrait }, { "MagnusSprite", Config.WizardSprite }, { "MagnusVanillaGender", "Male" }, { "MagnusVanillaFirstname", "Magnus" }, { "MagnusVanillaName", "Magnus" }, { "MagnusGenderbentName", "Magna" }, { "MagnusVanillaNickname", "Razzy" }, { "MagnusGenderbentFirstname", "Magna" }, { "MagnusGenderbentNickname", "Razzy" }, { "MagnusHasMultilanguageName", "No" },
                 { "MalayaGender", char.ToUpper(Config.MalayaGender[0]) + Config.MalayaGender[1..].ToLower() }, { "MalayaMod", "RSV" }, { "MalayaName", Config.MalayaName }, { "MalayaPortrait", Config.MalayaPortrait }, { "MalayaSprite", Config.MalayaSprite }, { "MalayaVanillaGender", "Female" }, { "MalayaVanillaName", "" }, { "MalayaGenderbentName", "" }, { "MalayaHasMultilanguageName", "Yes" },
                 { "MarinerGender", char.ToUpper(Config.MarinerGender[0]) + Config.MarinerGender[1..].ToLower() }, { "MarinerMod", "SV" }, { "MarinerName", Config.MarinerName }, { "MarinerSprite", Config.MarinerSprite }, { "MarinerVanillaGender", "Male" }, { "MarinerVanillaName", "" }, { "MarinerGenderbentName", "" }, { "MarinerHasMultilanguageName", "Yes" },
                 { "MarlonGender", char.ToUpper(Config.MarlonGender[0]) + Config.MarlonGender[1..].ToLower() }, { "MarlonMod", "SV" }, { "MarlonName", Config.MarlonName }, { "MarlonPortrait", Config.MarlonPortrait }, { "MarlonSprite", Config.MarlonSprite }, { "MarlonVanillaGender", "Male" }, { "MarlonVanillaName", "" }, { "MarlonGenderbentName", "" }, { "MarlonHasMultilanguageName", "Yes" },
                 { "MarlonFayGender", char.ToUpper(Config.MarlonGender[0]) + Config.MarlonGender[1..].ToLower() }, { "MarlonFayMod", "SVE" }, { "MarlonFayName", Config.MarlonName }, { "MarlonFayPortrait", Config.MarlonPortrait }, { "MarlonFaySprite", Config.MarlonSprite }, { "MarlonFayVanillaGender", "Male" }, { "MarlonFayVanillaName", "MarlonFay" }, { "MarlonFayGenderbentName", "MarlenFay" }, { "MarlonFayHasMultilanguageName", "No" },
                 { "MarnieGender", char.ToUpper(Config.MarnieGender[0]) + Config.MarnieGender[1..].ToLower() }, { "MarnieMod", "SV" }, { "MarnieName", Config.MarnieName }, { "MarniePortrait", Config.MarniePortrait }, { "MarnieSprite", Config.MarnieSprite }, { "MarnieVanillaGender", "Female" }, { "MarnieVanillaName", "" }, { "MarnieGenderbentName", "" }, { "MarnieHasMultilanguageName", "Yes" },
                 { "MartinGender", char.ToUpper(Config.MartinGender[0]) + Config.MartinGender[1..].ToLower() }, { "MartinMod", "SVE" }, { "MartinName", Config.MartinName }, { "MartinPortrait", Config.MartinPortrait }, { "MartinSprite", Config.MartinSprite }, { "MartinVanillaGender", "Male" }, { "MartinVanillaName", "" }, { "MartinGenderbentName", "" }, { "MartinHasMultilanguageName", "Yes" },
                 { "MaruGender", char.ToUpper(Config.MaruGender[0]) + Config.MaruGender[1..].ToLower() }, { "MaruMod", "SV" }, { "MaruName", Config.MaruName }, { "MaruPortrait", Config.MaruPortrait }, { "MaruSprite", Config.MaruSprite }, { "MaruVanillaGender", "Female" }, { "MaruVanillaName", "" }, { "MaruGenderbentName", "" }, { "MaruHasMultilanguageName", "Yes" },
                 { "MorganGender", char.ToUpper(Config.MorganGender[0]) + Config.MorganGender[1..].ToLower() }, { "MorganMod", "SVE" }, { "MorganName", Config.MorganName }, { "MorganPortrait", Config.MorganPortrait }, { "MorganSprite", Config.MorganSprite }, { "MorganVanillaGender", "Male" }, { "MorganVanillaName", "" }, { "MorganGenderbentName", "" }, { "MorganHasMultilanguageName", "Yes" },
                 { "MorrisGender", char.ToUpper(Config.MorrisGender[0]) + Config.MorrisGender[1..].ToLower() }, { "MorrisMod", "SV" }, { "MorrisName", Config.MorrisName }, { "MorrisPortrait", Config.MorrisPortrait }, { "MorrisSprite", Config.MorrisSprite }, { "MorrisVanillaGender", "Male" }, { "MorrisVanillaName", "" }, { "MorrisGenderbentName", "" }, { "MorrisHasMultilanguageName", "Yes" },
                 { "MorrisTodGender", char.ToUpper(Config.MorrisGender[0]) + Config.MorrisGender[1..].ToLower() }, { "MorrisTodMod", "SVE" }, { "MorrisTodName", Config.MorrisName }, { "MorrisTodPortrait", Config.MorrisPortrait }, { "MorrisTodSprite", Config.MorrisSprite }, { "MorrisTodVanillaGender", "Male" }, { "MorrisTodVanillaName", "MorrisTod" }, { "MorrisTodGenderbentName", "MorrisaTod" }, { "MorrisTodHasMultilanguageName", "Yes" },
                 { "MrQiGender", char.ToUpper(Config.MrQiGender[0]) + Config.MrQiGender[1..].ToLower() }, { "MrQiMod", "SV" }, { "MrQiName", Config.MrQiName }, { "MrQiPortrait", Config.MrQiPortrait }, { "MrQiSprite", Config.MrQiSprite }, { "MrQiVanillaGender", "Male" }, { "MrQiVanillaName", "" }, { "MrQiGenderbentName", "" }, { "MrQiHasMultilanguageName", "Yes" },
                 { "NaomiGender", char.ToUpper(Config.NaomiGender[0]) + Config.NaomiGender[1..].ToLower() }, { "NaomiMod", "RSV" }, { "NaomiName", Config.NaomiName }, { "NaomiPortrait", Config.NaomiPortrait }, { "NaomiSprite", Config.NaomiSprite }, { "NaomiVanillaGender", "Female" }, { "NaomiVanillaName", "" }, { "NaomiGenderbentName", "" }, { "NaomiHasMultilanguageName", "Yes" },
                 { "OlgaGender", char.ToUpper(Config.OlgaGender[0]) + Config.OlgaGender[1..].ToLower() }, { "OlgaMod", "RSV" }, { "OlgaName", Config.OlgaName }, { "OlgaPortrait", Config.OlgaPortrait }, { "OlgaSprite", Config.OlgaSprite }, { "OlgaVanillaGender", "Female" }, { "OlgaVanillaName", "" }, { "OlgaGenderbentName", "" }, { "OlgaHasMultilanguageName", "Yes" },
                 { "OliviaGender", char.ToUpper(Config.OliviaGender[0]) + Config.OliviaGender[1..].ToLower() }, { "OliviaMod", "SVE" }, { "OliviaName", Config.OliviaName }, { "OliviaPortrait", Config.OliviaPortrait }, { "OliviaSprite", Config.OliviaSprite }, { "OliviaVanillaGender", "Female" }, { "OliviaVanillaName", "" }, { "OliviaGenderbentName", "" }, { "OliviaHasMultilanguageName", "Yes" },
                 { "ParrotBoyGender", char.ToUpper(Config.LeoGender[0]) + Config.LeoGender[1..].ToLower() }, { "ParrotBoyMod", "SV" }, { "ParrotBoyName", Config.LeoName }, { "ParrotBoyPortrait", Config.LeoPortrait }, { "ParrotBoySprite", Config.LeoSprite }, { "ParrotBoyVanillaGender", "Male" }, { "ParrotBoyVanillaName", "ParrotBoy" }, { "ParrotBoyGenderbentName", "ParrotGirl" }, { "ParrotBoyHasMultilanguageName", "Yes" },
                 { "PaulaGender", char.ToUpper(Config.PaulaGender[0]) + Config.PaulaGender[1..].ToLower() }, { "PaulaMod", "RSV" }, { "PaulaName", Config.PaulaName }, { "PaulaPortrait", Config.PaulaPortrait }, { "PaulaSprite", Config.PaulaSprite }, { "PaulaVanillaGender", "Female" }, { "PaulaVanillaName", "" }, { "PaulaGenderbentName", "" }, { "PaulaHasMultilanguageName", "Yes" },
                 { "PamGender", char.ToUpper(Config.PamGender[0]) + Config.PamGender[1..].ToLower() }, { "PamMod", "SV" }, { "PamName", Config.PamName }, { "PamPortrait", Config.PamPortrait }, { "PamSprite", Config.PamSprite }, { "PamVanillaGender", "Female" }, { "PamVanillaName", "" }, { "PamGenderbentName", "" }, { "PamHasMultilanguageName", "Yes" },
                 { "PeachesGender", char.ToUpper(Config.PeachesGender[0]) + Config.PeachesGender[1..].ToLower() }, { "PeachesMod", "SVE" }, { "PeachesName", Config.PeachesName }, { "PeachesPortrait", Config.PeachesPortrait }, { "PeachesSprite", Config.PeachesSprite }, { "PeachesVanillaGender", "Female" }, { "PeachesVanillaName", "" }, { "PeachesGenderbentName", "" }, { "PeachesHasMultilanguageName", "Yes" },
                 { "PennyGender", char.ToUpper(Config.PennyGender[0]) + Config.PennyGender[1..].ToLower() }, { "PennyMod", "SV" }, { "PennyName", Config.PennyName }, { "PennyPortrait", Config.PennyPortrait }, { "PennySprite", Config.PennySprite }, { "PennyVanillaGender", "Female" }, { "PennyVanillaName", "" }, { "PennyGenderbentName", "" }, { "PennyHasMultilanguageName", "Yes" },
                 { "PhilipGender", char.ToUpper(Config.PhilipGender[0]) + Config.PhilipGender[1..].ToLower() }, { "PhilipMod", "RSV" }, { "PhilipName", Config.PhilipName }, { "PhilipPortrait", Config.PhilipPortrait }, { "PhilipSprite", Config.PhilipSprite }, { "PhilipVanillaGender", "Male" }, { "PhilipVanillaName", "" }, { "PhilipGenderbentName", "" }, { "PhilipHasMultilanguageName", "Yes" },
                 { "PierreGender", char.ToUpper(Config.PierreGender[0]) + Config.PierreGender[1..].ToLower() }, { "PierreMod", "SV" }, { "PierreName", Config.PierreName }, { "PierrePortrait", Config.PierrePortrait }, { "PierreSprite", Config.PierreSprite }, { "PierreVanillaGender", "Male" }, { "PierreVanillaName", "" }, { "PierreGenderbentName", "" }, { "PierreHasMultilanguageName", "Yes" },
                 { "PikaGender", char.ToUpper(Config.PikaGender[0]) + Config.PikaGender[1..].ToLower() }, { "PikaMod", "RSV" }, { "PikaName", Config.PikaName }, { "PikaPortrait", Config.PikaPortrait }, { "PikaSprite", Config.PikaSprite }, { "PikaVanillaGender", "Male" }, { "PikaVanillaName", "" }, { "PikaGenderbentName", "" }, { "PikaHasMultilanguageName", "Yes" },
                 { "PipoGender", char.ToUpper(Config.PipoGender[0]) + Config.PipoGender[1..].ToLower() }, { "PipoMod", "RSV" }, { "PipoName", Config.PipoName }, { "PipoPortrait", Config.PipoPortrait }, { "PipoSprite", Config.PipoSprite }, { "PipoVanillaGender", "Male" }, { "PipoVanillaName", "" }, { "PipoGenderbentName", "" }, { "PipoHasMultilanguageName", "Yes" },
                 { "PlayerGender", playerGender }, { "PlayerName", playerName }, { "PlayerHasMultilanguageName", "No" },
                 { "RamGender", char.ToUpper(Config.RobinGender[0]) + Config.RobinGender[1..].ToLower() }, { "RamMod", "RAM" }, { "RamName", "Robin" }, { "RamHasMultilanguageName", "No" },
                 { "RaeriyalaGender", char.ToUpper(Config.RaeriyalaGender[0]) + Config.RaeriyalaGender[1..].ToLower() }, { "RaeriyalaMod", "RSV" }, { "RaeriyalaName", Config.RaeriyalaName }, { "RaeriyalaPortrait", Config.RaeriyalaPortrait }, { "RaeriyalaSprite", Config.RaeriyalaSprite }, { "RaeriyalaVanillaGender", "Female" }, { "RaeriyalaVanillaName", "" }, { "RaeriyalaGenderbentName", "" }, { "RaeriyalaHasMultilanguageName", "Yes" },
                 { "RazolynGender", "Female" }, { "RazolynMod", "RAZ" }, { "RazolynName", "Razolyn" }, { "RazolynPortrait", Config.RazolynPortrait }, { "RazolynSprite", Config.RazolynSprite }, { "RazolynVanillaName", "Razolyn" }, { "RazolynGenderbentName", "" }, { "RazolynHasMultilanguageName", "Yes" },
                 { "RichardGender", char.ToUpper(Config.RichardGender[0]) + Config.RichardGender[1..].ToLower() }, { "RichardMod", "RSV" }, { "RichardName", Config.RichardName }, { "RichardPortrait", Config.RichardPortrait }, { "RichardSprite", Config.RichardSprite }, { "RichardVanillaGender", "Male" }, { "RichardVanillaName", "" }, { "RichardGenderbentName", "" }, { "RichardHasMultilanguageName", "Yes" },
                 { "RobinGender", char.ToUpper(Config.RobinGender[0]) + Config.RobinGender[1..].ToLower() }, { "RobinMod", "SV" }, { "RobinName", Config.RobinName }, { "RobinPortrait", Config.RobinPortrait }, { "RobinSprite", Config.RobinSprite }, { "RobinVanillaGender", "Female" }, { "RobinVanillaName", "" }, { "RobinGenderbentName", "" }, { "RobinHasMultilanguageName", "Yes" },
                 { "SafariGuyGender", char.ToUpper(Config.SnailGender[0]) + Config.SnailGender[1..].ToLower() }, { "SafariGuyMod", "SV" }, { "SafariGuyName", Config.SnailName }, { "SafariGuyPortrait", Config.SnailPortrait }, { "SafariGuySprite", Config.SnailSprite }, { "SafariGuyVanillaGender", "Male" }, { "SafariGuyVanillaName", "SafariGuy" }, { "SafariGuyGenderbentName", "SafariGirl" }, { "SafariGuyHasMultilanguageName", "No" },
                 { "SamGender", char.ToUpper(Config.SamGender[0]) + Config.SamGender[1..].ToLower() }, { "SamMod", "SV" }, { "SamLongname", Config.SamLongname }, { "SamName", Config.SamName }, { "SamNickname", Config.SamNickname }, { "SamPortrait", Config.SamPortrait }, { "SamSprite", Config.SamSprite }, { "SamVanillaGender", "Male" }, { "SamVanillaLongname", "" }, { "SamVanillaName", "" }, { "SamVanillaNickname", "" }, { "SamGenderbentLongname", "" }, { "SamGenderbentName", "" }, { "SamGenderbentNickname", "" }, { "SamHasMultilanguageName", "Yes" },
                 { "SandyGender", char.ToUpper(Config.SandyGender[0]) + Config.SandyGender[1..].ToLower() }, { "SandyMod", "SV" }, { "SandyName", Config.SandyName }, { "SandyPortrait", Config.SandyPortrait }, { "SandySprite", Config.SandySprite }, { "SandyVanillaGender", "Female" }, { "SandyVanillaName", "" }, { "SandyGenderbentName", "" }, { "SandyHasMultilanguageName", "Yes" },
                 { "SariGender", char.ToUpper(Config.SariGender[0]) + Config.SariGender[1..].ToLower() }, { "SariMod", "RSV" }, { "SariName", Config.SariName }, { "SariPortrait", Config.SariPortrait }, { "SariSprite", Config.SariSprite }, { "SariVanillaGender", "Female" }, { "SariVanillaName", "" }, { "SariGenderbentName", "" }, { "SariHasMultilanguageName", "Yes" },
                 { "ScarlettGender", char.ToUpper(Config.ScarlettGender[0]) + Config.ScarlettGender[1..].ToLower() }, { "ScarlettMod", "SVE" }, { "ScarlettName", Config.ScarlettName }, { "ScarlettPortrait", Config.ScarlettPortrait }, { "ScarlettSprite", Config.ScarlettSprite }, { "ScarlettVanillaGender", "Female" }, { "ScarlettVanillaName", "" }, { "ScarlettGenderbentName", "" }, { "ScarlettHasMultilanguageName", "Yes" },
                 { "SeanGender", char.ToUpper(Config.SeanGender[0]) + Config.SeanGender[1..].ToLower() }, { "SeanMod", "RSV" }, { "SeanName", Config.SeanName }, { "SeanPortrait", Config.SeanPortrait }, { "SeanSprite", Config.SeanSprite }, { "SeanVanillaGender", "Male" }, { "SeanVanillaName", "" }, { "SeanGenderbentName", "" }, { "SeanHasMultilanguageName", "Yes" },
                 { "SebastianGender", char.ToUpper(Config.SebastianGender[0]) + Config.SebastianGender[1..].ToLower() }, { "SebastianMod", "SV" }, { "SebastianName", Config.SebastianName }, { "SebastianNickname", Config.SebastianNickname }, { "SebastianPortrait", Config.SebastianPortrait }, { "SebastianSprite", Config.SebastianSprite }, { "SebastianVanillaGender", "Male" }, { "SebastianVanillaName", "" }, { "SebastianVanillaNickname", "" }, { "SebastianGenderbentName", "" }, { "SebastianGenderbentNickname", "" }, { "SebastianHasMultilanguageName", "Yes" },
                 { "ShaneGender", char.ToUpper(Config.ShaneGender[0]) + Config.ShaneGender[1..].ToLower() }, { "ShaneMod", "SV" }, { "ShaneName", Config.ShaneName }, { "ShanePortrait", Config.ShanePortrait }, { "ShaneSprite", Config.ShaneSprite }, { "ShaneVanillaGender", "Male" }, { "ShaneVanillaName", "" }, { "ShaneGenderbentName", "" }, { "ShaneHasMultilanguageName", "Yes" },
                 { "ShaniceGender", char.ToUpper(Config.ShaniceGender[0]) + Config.ShaniceGender[1..].ToLower() }, { "ShaniceMod", "RSV" }, { "ShaniceName", Config.ShaniceName }, { "ShanicePortrait", Config.ShanicePortrait }, { "ShaniceSprite", Config.ShaniceSprite }, { "ShaniceVanillaGender", "Female" }, { "ShaniceVanillaName", "" }, { "ShaniceGenderbentName", "" }, { "ShaniceHasMultilanguageName", "Yes" },
                 { "ShiroGender", char.ToUpper(Config.ShiroGender[0]) + Config.ShiroGender[1..].ToLower() }, { "ShiroMod", "RSV" }, { "ShiroName", Config.ShiroName }, { "ShiroPortrait", Config.ShiroPortrait }, { "ShiroSprite", Config.ShiroSprite }, { "ShiroVanillaGender", "Male" }, { "ShiroVanillaName", "" }, { "ShiroGenderbentName", "" }, { "ShiroHasMultilanguageName", "Yes" },
                 { "SnailGender", char.ToUpper(Config.SnailGender[0]) + Config.SnailGender[1..].ToLower() }, { "SnailMod", "SV" }, { "SnailName", Config.SnailName }, { "SnailPortrait", Config.SnailPortrait }, { "SnailSprite", Config.SnailSprite }, { "SnailVanillaGender", "Male" }, { "SnailVanillaName", "" }, { "SnailGenderbentName", "" }, { "SnailHasMultilanguageName", "Yes" },
                 { "SonnyGender", char.ToUpper(Config.SonnyGender[0]) + Config.SonnyGender[1..].ToLower() }, { "SonnyMod", "RSV" }, { "SonnyName", Config.SonnyName }, { "SonnyPortrait", Config.SonnyPortrait }, { "SonnySprite", Config.SonnySprite }, { "SonnyVanillaGender", "Male" }, { "SonnyVanillaName", "" }, { "SonnyGenderbentName", "" }, { "SonnyHasMultilanguageName", "Yes" },
                 { "SophiaGender", char.ToUpper(Config.SophiaGender[0]) + Config.SophiaGender[1..].ToLower() }, { "SophiaMod", "SVE" }, { "SophiaName", Config.SophiaName }, { "SophiaPortrait", Config.SophiaPortrait }, { "SophiaSprite", Config.SophiaSprite }, { "SophiaVanillaGender", "Female" }, { "SophiaVanillaName", "" }, { "SophiaGenderbentName", "" }, { "SophiaHasMultilanguageName", "Yes" },
                 { "SpouseGender", spouseGender }, { "SpouseName", spouseName }, { "SpouseHasMultilanguageName", "No" },
                 { "SusanGender", char.ToUpper(Config.SusanGender[0]) + Config.SusanGender[1..].ToLower() }, { "SusanMod", "SVE" }, { "SusanName", Config.SusanName }, { "SusanPortrait", Config.SusanPortrait }, { "SusanSprite", Config.SusanSprite }, { "SusanVanillaGender", "Female" }, { "SusanVanillaName", "" }, { "SusanGenderbentName", "" }, { "SusanHasMultilanguageName", "Yes" },
                 { "TortsGender", char.ToUpper(Config.TortsGender[0]) + Config.TortsGender[1..].ToLower() }, { "TortsMod", "RSV" }, { "TortsName", Config.TortsName }, { "TortsPortrait", Config.TortsPortrait }, { "TortsSprite", Config.TortsSprite }, { "TortsVanillaGender", "Male" }, { "TortsVanillaName", "" }, { "TortsGenderbentName", "" }, { "TortsHasMultilanguageName", "Yes" },
                 { "TrinnieGender", char.ToUpper(Config.TrinnieGender[0]) + Config.TrinnieGender[1..].ToLower() }, { "TrinnieMod", "RSV" }, { "TrinnieName", Config.TrinnieName }, { "TrinniePortrait", Config.TrinniePortrait }, { "TrinnieSprite", Config.TrinnieSprite }, { "TrinnieVanillaGender", "Female" }, { "TrinnieVanillaName", "" }, { "TrinnieGenderbentName", "" }, { "TrinnieHasMultilanguageName", "Yes" },
                 { "UndreyaGender", char.ToUpper(Config.UndreyaGender[0]) + Config.UndreyaGender[1..].ToLower() }, { "UndreyaMod", "RSV" }, { "UndreyaName", Config.UndreyaName }, { "UndreyaPortrait", Config.UndreyaPortrait }, { "UndreyaSprite", Config.UndreyaSprite }, { "UndreyaVanillaGender", "Female" }, { "UndreyaVanillaName", "" }, { "UndreyaGenderbentName", "" }, { "UndreyaHasMultilanguageName", "Yes" },
                 { "VeronicaGender", char.ToUpper(Config.VeronicaGender[0]) + Config.VeronicaGender[1..].ToLower() }, { "VeronicaMod", "RAM" }, { "VeronicaName", Config.VeronicaName }, { "VeronicaPortrait", Config.VeronicaPortrait }, { "VeronicaSprite", Config.VeronicaSprite }, { "VeronicaVanillaGender", "Female" }, { "VeronicaVanillaName", "" }, { "VeronicaGenderbentName", "" }, { "VeronicaHasMultilanguageName", "Yes" },
                 { "VeronicaorRobin", Config.VeronicaorRobin },
                 { "VictorGender", char.ToUpper(Config.VictorGender[0]) + Config.VictorGender[1..].ToLower() }, { "VictorMod", "SVE" }, { "VictorName", Config.VictorName }, { "VictorPortrait", Config.VictorPortrait }, { "VictorSprite", Config.VictorSprite }, { "VictorVanillaGender", "Male" }, { "VictorVanillaName", "" }, { "VictorGenderbentName", "" }, { "VictorHasMultilanguageName", "Yes" },
                 { "VincentGender", char.ToUpper(Config.VincentGender[0]) + Config.VincentGender[1..].ToLower() }, { "VincentMod", "SV" }, { "VincentName", Config.VincentName }, { "VincentNickname", Config.VincentNickname }, { "VincentPortrait", Config.VincentPortrait }, { "VincentSprite", Config.VincentSprite }, { "VincentVanillaGender", "Male" }, { "VincentVanillaName", "" }, { "VincentVanillaNickname", "" }, { "VincentGenderbentName", "" }, { "VincentGenderbentNickname", "" }, { "VincentHasMultilanguageName", "Yes" },
                 { "WelwickGender", char.ToUpper(Config.WelwickGender[0]) + Config.WelwickGender[1..].ToLower() }, { "WelwickMod", "SV" }, { "WelwickName", Config.WelwickName }, { "WelwickSprite", Config.WelwickSprite }, { "WelwickVanillaGender", "Female" }, { "WelwickVanillaName", "" }, { "WelwickGenderbentName", "" }, { "WelwickHasMultilanguageName", "Yes" },
                 { "WillyGender", char.ToUpper(Config.WillyGender[0]) + Config.WillyGender[1..].ToLower() }, { "WillyMod", "SV" }, { "WillyName", Config.WillyName }, { "WillyPortrait", Config.WillyPortrait }, { "WillySprite", Config.WillySprite }, { "WillyVanillaGender", "Male" }, { "WillyVanillaName", "" }, { "WillyGenderbentName", "" }, { "WillyHasMultilanguageName", "Yes" },
                 { "WitchGender", char.ToUpper(Config.WitchGender[0]) + Config.WitchGender[1..].ToLower() }, { "WitchMod", "SV" }, { "WitchSprite", Config.WitchSprite }, { "WitchVanillaGender", "Female" }, { "WitchVanillaName", "Witch" }, { "WitchHasMultilanguageName", "No" },
                 { "WizardGender", char.ToUpper(Config.WizardGender[0]) + Config.WizardGender[1..].ToLower() }, { "WizardMod", "SV" }, { "WizardFirstname", Config.WizardFirstname }, { "WizardName", Config.WizardName }, { "WizardNickname", Config.WizardNickname }, { "WizardPortrait", Config.WizardPortrait }, { "WizardSprite", Config.WizardSprite }, { "WizardVanillaGender", "Male" }, { "WizardVanillaFirstname", "" }, { "WizardVanillaName", "" }, { "WizardGenderbentName", "" }, { "WizardVanillaNickname", "" }, { "WizardGenderbentFirstname", "" }, { "WizardGenderbentNickname", "" }, { "WizardHasMultilanguageName", "Yes" },
                 { "WormsMod", "SV" }, { "WormsSprite", Config.WormsSprite }, { "WormsVanillaName", "Worms" },
                 { "YsabelleGender", char.ToUpper(Config.YsabelleGender[0]) + Config.YsabelleGender[1..].ToLower() }, { "YsabelleMod", "RSV" }, { "YsabelleName", Config.YsabelleName }, { "YsabellePortrait", Config.YsabellePortrait }, { "YsabelleSprite", Config.YsabelleSprite }, { "YsabelleVanillaGender", "Female" }, { "YsabelleVanillaName", "" }, { "YsabelleGenderbentName", "" }, { "YsabelleHasMultilanguageName", "Yes" },
                 { "YuumaGender", char.ToUpper(Config.YuumaGender[0]) + Config.YuumaGender[1..].ToLower() }, { "YuumaMod", "RSV" }, { "YuumaName", Config.YuumaName }, { "YuumaPortrait", Config.YuumaPortrait }, { "YuumaSprite", Config.YuumaSprite }, { "YuumaVanillaGender", "Male" }, { "YuumaVanillaName", "" }, { "YuumaGenderbentName", "" }, { "YuumaHasMultilanguageName", "Yes" },
                 { "ZayneGender", char.ToUpper(Config.ZayneGender[0]) + Config.ZayneGender[1..].ToLower() }, { "ZayneMod", "RSV" }, { "ZayneName", Config.ZayneName }, { "ZaynePortrait", Config.ZaynePortrait }, { "ZayneSprite", Config.ZayneSprite }, { "ZayneVanillaGender", "Male" }, { "ZayneVanillaName", "" }, { "ZayneGenderbentName", "" }, { "ZayneHasMultilanguageName", "Yes" }
            };
            villagers = _villagers;
        }
        public void PathsSearch()
        {
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            string modpath = "";
            string modname = "ChangeDialogues";
            if (helper.DirectoryPath.Contains(modname))
                modpath = helper.DirectoryPath.Replace(div + modname, "");
            string[] chdpath = Directory.GetDirectories(modpath, "[CHD]*", SearchOption.AllDirectories);
            string[] characterfileschd = Array.Empty<string>();
            string[] portraitfileschd = Array.Empty<string>();
            for (int i = 0; i < chdpath.Length; i++)
            {
                string dirchdc = "";
                string dirchdl = "";
                string dirchdm = "";
                string dirchdp = "";
                string[] chddirc = Directory.EnumerateDirectories(chdpath[i], "Characters", SearchOption.AllDirectories).ToArray();
                if (chddirc.Length >= 1)
                    dirchdc = chddirc[0];
                string[] chddirl = Directory.EnumerateDirectories(chdpath[i], "LooseSprites", SearchOption.AllDirectories).ToArray();
                if (chddirl.Length >= 1)
                    dirchdl = chddirl[0];
                string[] chddirm = Directory.EnumerateDirectories(chdpath[i], "Maps", SearchOption.AllDirectories).ToArray();
                if (chddirm.Length >= 1)
                    dirchdm = chddirm[0];
                string[] chddirp = Directory.EnumerateDirectories(chdpath[i], "Portraits", SearchOption.AllDirectories).ToArray();
                if (chddirp.Length >= 1)
                    dirchdp = chddirp[0];
                int llc = dirchdc.Length + 1;
                int lll = dirchdl.Length + 1;
                int llm = dirchdm.Length + 1;
                int llp = dirchdp.Length + 1;
                string[] characterfileschdc = Array.Empty<string>();
                string[] characterfileschdl = Array.Empty<string>();
                string[] characterfileschdm = Array.Empty<string>();
                string[] portraitfileschdp = Array.Empty<string>();
                if (Directory.Exists(dirchdc))
                    characterfileschdc = Directory.EnumerateFiles(dirchdc, "*.png", SearchOption.AllDirectories).ToArray();
                if (Directory.Exists(dirchdl))
                    characterfileschdl = Directory.EnumerateFiles(dirchdl, "*.png", SearchOption.AllDirectories).ToArray();
                if (Directory.Exists(dirchdm))
                    characterfileschdm = Directory.EnumerateFiles(dirchdm, "*.png", SearchOption.AllDirectories).ToArray();
                if (Directory.Exists(dirchdp))
                    portraitfileschdp = Directory.EnumerateFiles(dirchdp, "*.png", SearchOption.AllDirectories).ToArray();
                characterfileschdc = Array.FindAll(characterfileschdc, e => !e.Contains(div + ".", StringComparison.CurrentCulture)).ToArray();
                characterfileschdl = Array.FindAll(characterfileschdl, e => !e.Contains(div + ".", StringComparison.CurrentCulture)).ToArray();
                characterfileschdm = Array.FindAll(characterfileschdm, e => !e.Contains(div + ".", StringComparison.CurrentCulture)).ToArray();
                portraitfileschdp = Array.FindAll(portraitfileschdp, e => !e.Contains(div + ".", StringComparison.CurrentCulture)).ToArray();
                for (int j = 0; j < characterfileschdc.Length; j++)
                {
                    characterfileschdc[j] = characterfileschdc[j][llc..^4];
                    if (characterfileschdc[j].Contains(div, StringComparison.CurrentCulture))
                        characterfileschdc[j] = characterfileschdc[j][(characterfileschdc[j].IndexOf(div) + 1)..];
                }
                for (int j = 0; j < characterfileschdl.Length; j++)
                {
                    characterfileschdl[j] = characterfileschdl[j][lll..^4];
                    if (characterfileschdl[j].Contains(div, StringComparison.CurrentCulture))
                        characterfileschdl[j] = characterfileschdl[j][(characterfileschdl[j].IndexOf(div) + 1)..];
                }
                for (int j = 0; j < characterfileschdm.Length; j++)
                {
                    characterfileschdm[j] = characterfileschdm[j][llm..^4];
                    if (characterfileschdm[j].Contains(div, StringComparison.CurrentCulture))
                        characterfileschdm[j] = characterfileschdm[j][(characterfileschdm[j].IndexOf(div) + 1)..];
                }
                for (int j = 0; j < portraitfileschdp.Length; j++)
                {
                    portraitfileschdp[j] = portraitfileschdp[j][llp..^4];
                    if (portraitfileschdp[j].Contains(div, StringComparison.CurrentCulture))
                        portraitfileschdp[j] = portraitfileschdp[j][(portraitfileschdp[j].IndexOf(div) + 1)..];
                }
                characterfileschdc = characterfileschdc.Concat(characterfileschdl).ToArray();
                characterfileschdc = characterfileschdc.Concat(characterfileschdm).ToArray();
                characterfileschd = characterfileschd.Concat(characterfileschdc).ToArray();
                portraitfileschd = portraitfileschd.Concat(portraitfileschdp).ToArray();
            }
            string[] svpath = Directory.GetDirectories(modpath, "[CP] Change Dialogues", SearchOption.AllDirectories);
            string dirsvc = "";
            string dirsvl = "";
            string dirsvm = "";
            string dirsvp = "";
            if (svpath.Length >= 1)
            {
                modpaths.Add("svpath", svpath[0]);
                string[] svdirc = Directory.GetDirectories(svpath[0], "Characters", SearchOption.AllDirectories);
                if (svdirc.Length == 1)
                    dirsvc = svdirc[0];
                string[] svdirl = Directory.GetDirectories(svpath[0], "LooseSprites", SearchOption.AllDirectories);
                if (svdirl.Length == 1)
                    dirsvl = svdirl[0];
                string[] svdirm = Directory.GetDirectories(svpath[0], "Maps", SearchOption.AllDirectories);
                if (svdirm.Length == 1)
                    dirsvm = svdirm[0];
                string[] svdirp = Directory.GetDirectories(svpath[0], "Portraits", SearchOption.AllDirectories);
                if (svdirp.Length == 1)
                    dirsvp = svdirp[0];
            }
            string dirsvec = "";
            string dirsvep = "";
            string dirsvet = "";
            if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
            {
                string[] svepath = Directory.GetDirectories(modpath, "[CP] Stardew Valley Expanded", SearchOption.AllDirectories);
                if (svepath.Length >= 1)
                {
                    modpaths.Add("svepath", svepath[0]);
                    string[] svedirc = Directory.GetDirectories(svepath[0], "OverworldSprites", SearchOption.AllDirectories);
                    if (svedirc.Length == 1)
                        dirsvec = svedirc[0];
                    string[] svedirp = Directory.GetDirectories(svepath[0], "Portraits", SearchOption.AllDirectories);
                    if (svedirp.Length == 1)
                        dirsvep = svedirp[0];
                    string[] svedirt = Directory.GetDirectories(svepath[0], "Tilesheets", SearchOption.AllDirectories);
                    if (svedirt.Length == 1)
                        dirsvet = svedirt[0];
                }
            }
            string dirramc = "";
            string dirramp = "";
            if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
            {
                string[] rampath = Directory.GetDirectories(modpath, "[CP] Robin Romance w Veronica", SearchOption.AllDirectories);
                if (rampath.Length >= 1)
                {
                    modpaths.Add("rampath", rampath[0]);
                    string[] ramdirc = Directory.GetDirectories(rampath[0], "Characters", SearchOption.AllDirectories);
                    if (ramdirc.Length >= 1)
                        dirramc = ramdirc[0];
                    string[] ramdirp = Directory.GetDirectories(rampath[0], "Portraits", SearchOption.AllDirectories);
                    if (ramdirp.Length >= 1)
                        dirramp = ramdirp[0];
                }
            }
            string dirrsvc = "";
            string dirrsvp = "";
            if (helper.ModRegistry.IsLoaded("Rafseazz.RSVCP"))
            {
                string[] rsvpath = Directory.GetDirectories(modpath, "[CP] Ridgeside Village", SearchOption.AllDirectories);
                if (rsvpath.Length == 1)
                {
                    modpaths.Add("rsvpath", rsvpath[0]);
                    string[] rsvdirc = Directory.GetDirectories(rsvpath[0], "Characters", SearchOption.AllDirectories);
                    if (rsvdirc.Length >= 1)
                        dirrsvc = rsvdirc[0];
                    string[] rsvdirp = Directory.GetDirectories(rsvpath[0], "Portraits", SearchOption.AllDirectories);
                    if (rsvdirp.Length >= 1)
                        dirrsvp = rsvdirp[0];
                }
            }
            int lsvc = dirsvc.Length + 1;
            int lsvl = dirsvl.Length + 1;
            int lsvm = dirsvm.Length + 1;
            int lsvp = dirsvp.Length + 1;
            int lsvec = dirsvec.Length + 1;
            int lsvep = dirsvep.Length + 1;
            int lsvet = dirsvet.Length + 1;
            int lramc = dirramc.Length + 1;
            int lramp = dirramp.Length + 1;
            int lrsvc = dirrsvc.Length + 1;
            int lrsvp = dirrsvp.Length + 1;
            if (Directory.Exists(dirsvc))
            {
                characterfiles = Directory.GetFiles(dirsvc, "*.png");
                for (int i = 0; i < characterfiles.Length; i++)
                {
                    characterfiles[i] = characterfiles[i][lsvc..^4];
                    if (characterfiles[i].Contains(div, StringComparison.CurrentCulture))
                        characterfiles[i] = characterfiles[i][(characterfiles[i].IndexOf(div) + 1)..];
                }
            }
            characterfiles = characterfiles.Concat(characterfileschd).ToArray();
            for (int i = 0; i < characterfiles.Length; i++)
                if (characterfiles[i].Contains("Cursors", StringComparison.CurrentCulture))
                    characterfiles[i] = characterfiles[i][7..];
            string[] characterfilesl = Array.Empty<string>();
            if (Directory.Exists(dirsvl))
            {
                characterfilesl = Directory.GetFiles(dirsvl, "*.png", SearchOption.AllDirectories);
                for (int i = 0; i < characterfilesl.Length; i++)
                {
                    characterfilesl[i] = characterfilesl[i][lsvl..^4];
                    if (characterfilesl[i].Contains(div, StringComparison.CurrentCulture))
                        characterfilesl[i] = characterfilesl[i][(characterfilesl[i].IndexOf(div) + 1)..];
                    if (characterfilesl[i].Contains("Cursors", StringComparison.CurrentCulture))
                        characterfilesl[i] = characterfilesl[i][7..];
                }
            }
            characterfiles = characterfiles.Concat(characterfilesl).ToArray();
            string[] characterfilesm = Array.Empty<string>();
            if (Directory.Exists(dirsvm))
            {
                characterfilesm = Directory.GetFiles(dirsvm, "*.png", SearchOption.AllDirectories);
                for (int i = 0; i < characterfilesm.Length; i++)
                {
                    characterfilesm[i] = characterfilesm[i][lsvm..^4];
                    if (characterfilesm[i].Contains(div, StringComparison.CurrentCulture))
                        characterfilesm[i] = characterfilesm[i][(characterfilesm[i].IndexOf(div) + 1)..];
                }
            }
            characterfiles = characterfiles.Concat(characterfilesm).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("-24-25", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("2", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("3", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("BundleSprites", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("ClothesTherapy", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("cowPhotos", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("DAC", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("DAJ", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("DesertTiles", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("Festivals", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("Joja", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("JunimoNote", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("LFL", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("MMO", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("Pants", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("Picture", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("RAM", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("RAZ", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("Razolyn", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("SeaMonster", StringComparison.CurrentCulture)).ToArray();
            characterfiles = Array.FindAll(characterfiles, e => !e.Contains("SVE", StringComparison.CurrentCulture)).ToArray();
            string[] characterfilessve = Array.Empty<string>();
            string[] characterfilestsve = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
            {
                if (Directory.Exists(dirsvec))
                    characterfilessve = Directory.GetFiles(dirsvec, "*.png", SearchOption.AllDirectories);
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Adventurers", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Animals", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("ApplesSad", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Axel", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Brooklyn", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Charlie", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Chloe", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Farmer", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Hank", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("HighlandsDwarf", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Jace", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Jolyne", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Junimos", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("JPKsprite", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Miscellaneous", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Monsters", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("NoSprites", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Treyvon", StringComparison.CurrentCulture)).ToArray();
                characterfilessve = Array.FindAll(characterfilessve, e => !e.Contains("Zoey", StringComparison.CurrentCulture)).ToArray();
                if (Directory.Exists(dirsvet))
                    characterfilestsve = Directory.GetFiles(dirsvet, "*.png", SearchOption.AllDirectories);
                characterfilestsve = Array.FindAll(characterfilestsve, e => e.Contains("Dusty", StringComparison.CurrentCulture)).ToArray();
                characterfilestsve = Array.FindAll(characterfilestsve, e => !e.Contains("DustyBottom", StringComparison.CurrentCulture)).ToArray();
                characterfilestsve = Array.FindAll(characterfilestsve, e => !e.Contains("DustyTop", StringComparison.CurrentCulture)).ToArray();
            }
            string[] characterfilesram = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
            {
                if (Directory.Exists(dirramc))
                    characterfilesram = Directory.GetFiles(dirramc, "*.png");
                characterfilesram = Array.FindAll(characterfilesram, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
                characterfilesram = Array.FindAll(characterfilesram, e => !e.Contains("Ram", StringComparison.CurrentCulture)).ToArray();
            }
            string[] characterfilesrsv = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("Rafseazz.RSVCP"))
            {
                if (Directory.Exists(dirrsvc))
                    characterfilesrsv = Directory.GetFiles(dirrsvc, "*.png");
                characterfilesrsv = Array.FindAll(characterfilesrsv, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
            }
            if (Directory.Exists(dirsvp))
            {
                portraitfiles = Directory.GetFiles(dirsvp, "*.png");
                for (int i = 0; i < portraitfiles.Length; i++)
                {
                    portraitfiles[i] = portraitfiles[i][lsvp..^4];
                    if (portraitfiles[i].Contains(div, StringComparison.CurrentCulture))
                        portraitfiles[i] = portraitfiles[i][(portraitfiles[i].IndexOf(div) + 1)..];
                }
            }
            portraitfiles = portraitfiles.Concat(portraitfileschd).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("6", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("DAC", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("DAJ", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("LFL", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("MMO", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("Razolyn", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("RAM", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("Raz", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("RAZ", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("Sad", StringComparison.CurrentCulture)).ToArray();
            portraitfiles = Array.FindAll(portraitfiles, e => !e.Contains("SVE", StringComparison.CurrentCulture)).ToArray();
            string[] portraitfilessve = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
            {
                if (Directory.Exists(dirsvep))
                    portraitfilessve = Directory.GetFiles(dirsvep, "*.png", SearchOption.AllDirectories);
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("6", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("ApplesSad", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Axel", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Brooklyn", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Chloe", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("HighlandsDwarf", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("HighResSad", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Jace", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Jolyne", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Junimo", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("LFL", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Mermaid", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("NoPortraits", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("RAZ", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Razolyn", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Shop", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Suki", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Vendor", StringComparison.CurrentCulture)).ToArray();
                portraitfilessve = Array.FindAll(portraitfilessve, e => !e.Contains("Zoey", StringComparison.CurrentCulture)).ToArray();
            }
            string[] portraitfilesram = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
            {
                if (Directory.Exists(dirramp))
                    portraitfilesram = Directory.GetFiles(dirramp, "*.png");
                portraitfilesram = Array.FindAll(portraitfilesram, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
                portraitfilesram = Array.FindAll(portraitfilesram, e => !e.Contains("Ram", StringComparison.CurrentCulture)).ToArray();
            }
            string[] portraitfilesrsv = Array.Empty<string>();
            if (helper.ModRegistry.IsLoaded("Rafseazz.RSVCP"))
            {
                if (Directory.Exists(dirrsvp))
                    portraitfilesrsv = Directory.GetFiles(dirrsvp, "*.png");
                portraitfilesrsv = Array.FindAll(portraitfilesrsv, e => !e.Contains("_", StringComparison.CurrentCulture)).ToArray();
            }
            for (int i = 0; i < characterfilessve.Length; i++)
            {
                characterfilessve[i] = characterfilessve[i][lsvec..^4];
                if (characterfilessve[i].Contains(div, StringComparison.CurrentCulture))
                    characterfilessve[i] = characterfilessve[i][(characterfilessve[i].IndexOf(div) + 1)..];
            }
            for (int i = 0; i < characterfilestsve.Length; i++)
            {
                characterfilestsve[i] = characterfilestsve[i][lsvet..^4];
                if (characterfilestsve[i].Contains(div, StringComparison.CurrentCulture))
                    characterfilestsve[i] = characterfilestsve[i][(characterfilestsve[i].IndexOf(div) + 1)..];
                characterfilestsve[i] = (characterfilestsve[i][^6..] == "Bottom") ? characterfilestsve[i][..^6] :
                    (characterfilestsve[i][^3..] == "Top") ? characterfilestsve[i][..^3] : characterfilestsve[i];
            }
            for (int i = 0; i < characterfilesram.Length; i++)
            {
                characterfilesram[i] = characterfilesram[i][lramc..^4];
                if (characterfilesram[i].Contains(div, StringComparison.CurrentCulture))
                    characterfilesram[i] = characterfilesram[i][(characterfilesram[i].IndexOf(div) + 1)..];
            }
            for (int i = 0; i < characterfilesrsv.Length; i++)
            {
                characterfilesrsv[i] = characterfilesrsv[i][lrsvc..^4];
                if (characterfilesrsv[i].Contains(div, StringComparison.CurrentCulture))
                    characterfilesrsv[i] = characterfilesrsv[i][(characterfilesrsv[i].IndexOf(div) + 1)..];
            }
            characterfiles = characterfiles.Concat(characterfilessve).ToArray();
            characterfiles = characterfiles.Concat(characterfilestsve).ToArray();
            characterfiles = characterfiles.Concat(characterfilesram).ToArray();
            characterfiles = characterfiles.Concat(characterfilesrsv).ToArray();
            for (int i = 0; i < villagersnames.Length; i++)
                characterfiles = characterfiles.Where(w => w[..1].ToUpper() + w[1..] != villagersnames[i]).ToArray();
            characterfiles = characterfiles.Distinct().ToArray();
            for (int i = 0; i < portraitfilessve.Length; i++)
            {
                portraitfilessve[i] = portraitfilessve[i][lsvep..^4];
                if (portraitfilessve[i].Contains(div, StringComparison.CurrentCulture))
                    portraitfilessve[i] = portraitfilessve[i][(portraitfilessve[i].IndexOf(div) + 1)..];
            }
            for (int i = 0; i < portraitfilesram.Length; i++)
            {
                portraitfilesram[i] = portraitfilesram[i][lramp..^4];
                if (portraitfilesram[i].Contains(div, StringComparison.CurrentCulture))
                    portraitfilesram[i] = portraitfilesram[i][(portraitfilesram[i].IndexOf(div) + 1)..];
            }
            for (int i = 0; i < portraitfilesrsv.Length; i++)
            {
                portraitfilesrsv[i] = portraitfilesrsv[i][lrsvp..^4];
                if (portraitfilesrsv[i].Contains(div, StringComparison.CurrentCulture))
                    portraitfilesrsv[i] = portraitfilesrsv[i][(portraitfilesrsv[i].IndexOf(div) + 1)..];
            }
            portraitfiles = portraitfiles.Concat(portraitfilessve).ToArray();
            portraitfiles = portraitfiles.Concat(portraitfilesram).ToArray();
            portraitfiles = portraitfiles.Concat(portraitfilesrsv).ToArray();
            for (int i = 0; i < villagersnames.Length; i++)
            {
                portraitfiles = portraitfiles.Where(w => w[..1].ToUpper() + w[1..] != villagersnames[i]).ToArray();
            }
            portraitfiles = portraitfiles.Distinct().ToArray();
            foreach (string v in villagersnames)
            {
                if (v != "Bachelorettes" && v != "Bachelors" && v != "GilSprite" && v != "GuntherSilvian" && v != "Magnus" && v != "MarlonFay" && v != "MorrisTod" && v != "ParrotBoy" && v != "Player" && v != "Spouse" && v != "Worms")
                {
                    if (v != "Mariner" || v != "Welwick")
                    {
                        string[] retp = Array.FindAll(portraitfiles, e => e.Contains(v, StringComparison.CurrentCulture)).ToArray();
                        string[] retpf = Array.FindAll(retp, e => e.Equals(v + "Female", StringComparison.CurrentCulture)).ToArray();
                        string[] retpm = Array.FindAll(retp, e => e.Equals(v + "Male", StringComparison.CurrentCulture)).ToArray();
                        villagers.Add(v + "VanillaPortraitGender", "");
                        if (retpf.Length != 0 && retpm.Length != 0)
                            villagers[v + "VanillaPortraitGender"] = "FemaleMale";
                        if (retpf.Length != 0 && retpm.Length == 0)
                            villagers[v + "VanillaPortraitGender"] = "Female";
                        if (retpf.Length == 0 && retpm.Length != 0)
                            villagers[v + "VanillaPortraitGender"] = "Male";
                    }
                    string[] retc = Array.FindAll(characterfiles, e => e.Contains(v, StringComparison.CurrentCulture)).ToArray();
                    string[] retcf = Array.FindAll(retc, e => e.Equals(v + "Female", StringComparison.CurrentCulture)).ToArray();
                    string[] retcm = Array.FindAll(retc, e => e.Equals(v + "Male", StringComparison.CurrentCulture)).ToArray();
                    villagers.Add(v + "VanillaSpriteGender", "");
                    if (retcf.Length != 0 && retcm.Length != 0)
                        villagers[v + "VanillaSpriteGender"] = "FemaleMale";
                    if (retcf.Length != 0 && retcm.Length == 0)
                        villagers[v + "VanillaSpriteGender"] = "Female";
                    if (retcf.Length == 0 && retcm.Length != 0)
                        villagers[v + "VanillaSpriteGender"] = "Male";
                }
            }
            if (helper.ModRegistry.IsLoaded("loshionbottle.alexafterdark"))
            {
                string[] aadpath = Directory.GetDirectories(modpath, "[CP] Alex After Dark", SearchOption.AllDirectories);
                if (aadpath.Length == 0)
                    aadpath = Directory.GetDirectories(modpath, "[CP] After Dark Series - Sam", SearchOption.AllDirectories);
                if (aadpath.Length == 1)
                    modpaths.Add("aadpath", aadpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("gizzymo.canonfriendlyexpansion"))
            {
                string[] cfdpath = Directory.GetDirectories(modpath, "[CP] Canon Friendly Dialogue Expansion", SearchOption.AllDirectories);
                if (cfdpath.Length == 1)
                    modpaths.Add("cfdpath", cfdpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("Nachona.DateableCaroline"))
            {
                string[] dcapath = Directory.GetDirectories(modpath, "[CP] Dateable Caroline", SearchOption.AllDirectories);
                if (dcapath.Length == 1)
                    modpaths.Add("dcapath", dcapath[0]);
            }
            if (helper.ModRegistry.IsLoaded("Moralle.DatableJodi"))
            {
                string[] djopath = Directory.GetDirectories(modpath, "[CP] Datable Jodi", SearchOption.AllDirectories);
                if (djopath.Length == 1) 
                    modpaths.Add("djopath", djopath[0]);
            }
            if (helper.ModRegistry.IsLoaded("farmerjack.dialogue_expansions"))
            {
                string[] fdepath = Directory.GetDirectories(modpath, "[CP] farmerjack's Dialogue Expansions", SearchOption.AllDirectories);
                if (fdepath.Length == 1)
                    modpaths.Add("fdepath", fdepath[0]);
            }
            if (helper.ModRegistry.IsLoaded("mush.loveydovey"))
            {
                string[] lflpath = Directory.GetDirectories(modpath, "[CP] Looking for Love", SearchOption.AllDirectories);
                if (lflpath.Length == 1) 
                    modpaths.Add("lflpath", lflpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("Yoshimax.MarryMorris"))
            {
                string[] mmopath = Directory.GetDirectories(modpath, "[CP] Marry Morris", SearchOption.AllDirectories);
                if (mmopath.Length == 1) 
                    modpaths.Add("mmopath", mmopath[0]);
            }
            if (helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
            {
                string[] razpath = Directory.GetDirectories(modpath, "[CP]Razolyn", SearchOption.AllDirectories);
                if (razpath.Length == 1) 
                    modpaths.Add("razpath", razpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("loshionbottle.samafterdark"))
            {
                string[] sadpath = Directory.GetDirectories(modpath, "[CP] Sam After Dark", SearchOption.AllDirectories);
                if (sadpath.Length == 0)
                    sadpath = Directory.GetDirectories(modpath, "[CP] After Dark Series - Sam", SearchOption.AllDirectories);
                if (sadpath.Length == 1)
                    modpaths.Add("sadpath", sadpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("caterbottle.sebafterdark"))
            {
                string[] sedpath = Directory.GetDirectories(modpath, "[CP] Sebastian After Dark", SearchOption.AllDirectories);
                if (sedpath.Length == 0)
                    sedpath = Directory.GetDirectories(modpath, "[CP] After Dark Series - Sebastian", SearchOption.AllDirectories);
                if (sedpath.Length == 1) 
                    modpaths.Add("sedpath", sedpath[0]);
            }
            if (helper.ModRegistry.IsLoaded("linenpants.truelovevalley"))
            {
                string[] tlvpath = Directory.GetDirectories(modpath, "[CP] True Love Valley - A Romance Dialogue Expansion Pack", SearchOption.AllDirectories);
                if (tlvpath.Length == 1) 
                    modpaths.Add("tlvpath", tlvpath[0]);
            }
            string filePath = helper.DirectoryPath + div;
            if (File.Exists(filePath + "Portraits.json"))
            { 
                File.WriteAllText(filePath + "Portraits.json", string.Empty);
                File.WriteAllLines(filePath + "Portraits.json", Array.ConvertAll(portraitfiles, x => x.ToString()));
            }
            if (File.Exists(filePath + "Sprites.json"))
            {
                File.WriteAllText(filePath + "Sprites.json", string.Empty);
                File.WriteAllLines(filePath + "Sprites.json", Array.ConvertAll(characterfiles, x => x.ToString()));
            }
        }
        public string FixName(string variable, string villager, string type)
        {
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            variable = variable.IndexOf("*") == 0 ? variable[..1] == "*" ? variable[2..] : variable : variable;
            variable = variable.IndexOf("(") != -1 ? variable[..(variable.IndexOf("(") - 1)] : variable;
            villagers[villager + type] = variable;
            string filepath = helper.DirectoryPath + div + "config.json";
            string text = File.ReadAllText(filepath);
            text = text.Replace("some text", "new value");
            File.WriteAllText(filepath, text);
            try
            {
                foreach (var line in File.ReadLines(filepath))
                {
                    string file = line.Trim();
                    string t = villager + type;
                    file = file.Replace("\": \"", ":");
                    file = file.Replace("\"", "");
                    file = file.Replace(",", "");
                    int a1 = file.IndexOf(":");
                    int b2 = file.Length - file.IndexOf(":");
                    string word = "";
                    bool passed = false;
                    if (file.IndexOf(":") != -1)
                        word = file.Remove(a1, b2);
                    if (word == t)
                    {
                        string value = file.Remove(0, a1 + 1);
                        int h = value.Length - t.Length;
                        if (variable != value)
                        {
                            if (value.Length > 0)
                            {
                                if (villager != "Worms" && villager != "Razolyn")
                                {
                                    if (type == "Portrait" || type == "Sprite")
                                    {
                                        string g = "";
                                        if (type == "Portrait" && !portraitfiles.Contains(villager + villagers[villager + "Gender"] + variable) && villagers[villager + "Gender"] == "Female")
                                            g = "Male";
                                        if (type == "Portrait" && !portraitfiles.Contains(villager + villagers[villager + "Gender"] + variable) && villagers[villager + "Gender"] == "Male")
                                            g = "Female";
                                        if (type == "Sprite" && !characterfiles.Contains(villager + villagers[villager + "Gender"] + variable) && villagers[villager + "Gender"] == "Female")
                                            g = "Male";
                                        if (type == "Sprite" && !characterfiles.Contains(villager + villagers[villager + "Gender"] + variable) && villagers[villager + "Gender"] == "Male")
                                            g = "Female";
                                        this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                                        if (variable == "Vanilla" && type == "Portrait" && !portraitfiles.Contains(villager + villagers[villager + "Gender"]) && villagers[villager + "Gender"] != villagers[villager + "VanillaGender"])
                                            this.Monitor.Log("That villager portrait: " + variable + " is only for " + villagers[villager + "VanillaGender"] + " " + villager, LogLevel.Warn);
                                        if (variable == "Vanilla" && type == "Sprite" && !characterfiles.Contains(villager + villagers[villager + "Gender"]) && villagers[villager + "Gender"] != villagers[villager + "VanillaGender"])
                                            this.Monitor.Log("That villager sprite: " + variable + " is only for " + villagers[villager + "VanillaGender"] + " " + villager, LogLevel.Warn);
                                        if (variable != "Other" && variable != "Vanilla" && type == "Portrait" && !portraitfiles.Contains(villager + villagers[villager + "Gender"] + variable))
                                            this.Monitor.Log("That villager portrait: " + variable + " is only for " + g + " " + villager, LogLevel.Warn);
                                        if (variable != "Other" && variable != "Vanilla" && type == "Sprite" && !characterfiles.Contains(villager + villagers[villager + "Gender"] + variable))
                                            this.Monitor.Log("That villager sprite: " + variable + " is only for " + g + " " + villager, LogLevel.Warn);
                                        passed = true;
                                    }
                                }
                                if (!passed)
                                {
                                    if (villager == "Worms" || villager == "Razolyn")
                                        this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                                    else if (villager == "Razolyn" && type == "Portrait")
                                        this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                                    else if (villager == "Razolyn" && type == "Sprite")
                                        this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                                    else if (type == "Firstname" || type == "Longname" || type == "Name" || type == "Nickname")
                                    {
                                        if (villagers[villager + "Vanilla" + type] != "")
                                            this.Monitor.Log(t + ": " + villagers[villager + "Vanilla" + type], LogLevel.Info);
                                        else
                                            this.Monitor.Log(t + ": " + languagenames[villager + villagers[villager + "Gender"] + type + lang], LogLevel.Info);
                                    }
                                    else if (type != "Portrait" || type != "Sprite" || type != "Firstname" || type != "Longname" || type != "Name" || type != "Nickname")
                                        this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                                }
                            }
                            else if (value.Length == 0)
                            {
                                if ((villager != "Razolyn" && type == "Portrait") || (villager != "Razolyn" && type == "Sprite"))
                                {
                                    if (villagers[villager + "Vanilla" + type] != "")
                                        this.Monitor.Log(t + ": " + villagers[villager + "Vanilla" + type], LogLevel.Info);
                                    else
                                        this.Monitor.Log(t + ": " + languagenames[villager + villagers[villager + "Gender"] + type + lang], LogLevel.Info);
                                }
                                else if (type != "Portrait" || type != "Sprite")
                                    this.Monitor.Log(t + ": " + variable, LogLevel.Info);
                            }
                            else
                                WriteText("Error.json", "The configuration has a wrong format: " + line, false);
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                WriteText("Error.json", "The specified file was not found in: " + filepath, true);
            }
            return variable;
        }
        public string FixConf(string conf)
        {
            conf = Translate(conf, "SV").ToString().Contains("no translation") ? "\u00AD" : Translate(conf, "SV");
            return conf;
        }
        public static string Character(string villager, bool isLoaded, string mod, string type, string mod2)
        {
            string character = "";
            string mod1 = villagers[villager + "Mod"];
            character = (type == "P") ? villagers[villager + "Portrait"] :
                (type == "S") ? villagers[villager + "Sprite"] : character;
            if (mod2 == "SVE")
                mod1 = mod2;
            if (character == "Other")
                character = "Vanilla";
            else if (character == "Vanilla" || character == "Chest")
            {
                if (villagers.ContainsKey(villager + "VanillaGender") && villagers.ContainsKey(villager + "VanillaName") && mod1 == "SV" && villagers[villager + "VanillaGender"] == "Female")
                    character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") ? isLoaded ? mod : "Vanilla" : "Male";
                else if (villagers.ContainsKey(villager + "VanillaGender") && villagers.ContainsKey(villager + "VanillaName") && mod1 == "SVE" && villagers[villager + "VanillaGender"] == "Female")
                    character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") ? isLoaded ? mod : "" : "Male";
                else if (villagers.ContainsKey(villager + "VanillaGender") && villagers.ContainsKey(villager + "VanillaName") && mod1 == "SV" && villagers[villager + "VanillaGender"] == "Male")
                    character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") ? "Female" : isLoaded ? mod : "Vanilla";
                else if (villagers.ContainsKey(villager + "VanillaGender") && villagers.ContainsKey(villager + "VanillaName") && mod1 == "SVE" && villagers[villager + "VanillaGender"] == "Male")
                    character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") ? "Female" : isLoaded ? mod : "";
                else if (villagers[villager + "VanillaName"] == "Worms")
                    character = (character == "Vanilla") ? "" : (character == "Chest" && type == "S") ? "Chest" : character;
            }
            else if (character == "HighRes" && villagers[villager + "VanillaName"] != "Worms" && type == "S")
                character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") ? "Female" : "Male";
            else
                character = (villagers.ContainsKey(villager + "Gender") && villagers[villager + "Gender"] == "Female") && (villager != "Razolyn") ? "Female" + character : (villagers[villager + "VanillaName"] != "Worms" && villager != "Razolyn") ? "Male" + character : character;
            return character;
        }
        public static string Translate(string t, string m)
        {
            string output = "l";
            string modpath = "";
            string l = "";
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            string s = div + "i18n" + div;
            string lang = LocalizedContentManager.CurrentLanguageCode.ToString();
            lang = (lang == "" || lang == "de" || lang == "es" || lang == "fr" || lang == "hu" || lang == "it" || lang == "ja" || lang == "ko" || lang == "pt" || lang == "ru" || lang == "tr" || lang == "zh") ? lang : "default";
            l = lang;
            if (m == "SV" && modpaths.ContainsKey("svpath"))
            {
                lang = (lang == "default") ? "en" : lang;
                modpath = modpaths[m.ToLower() + "path"] + s + lang;
                lang = (lang == "en") ? "default" : lang;
                if (Directory.Exists(modpath))
                    l = lang;
                if (!Directory.Exists(modpath))
                    l = "default";
            }
            if (m == "AAD" && modpaths.ContainsKey("aadpath"))
            {
                modpath = modpaths[m.ToLower() + "path"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "CFD" && modpaths.ContainsKey("cfdpath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "DCA" && modpaths.ContainsKey("dcapath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "DJO" && modpaths.ContainsKey("djopath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "FDE" && modpaths.ContainsKey("fdepath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "LFL" && modpaths.ContainsKey("lflpath"))
            {
                modpath = modpaths[m.ToLower() + "path"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "MMO" && modpaths.ContainsKey(m.ToLower() + "path"))
            {
                modpath = modpaths["mmopath"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "RAM" && modpaths.ContainsKey("rampath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "RAZ" && modpaths.ContainsKey("razpath"))
            {
                lang = (lang == "default") ? "en" : lang;
                s = div + "content";
                modpath = modpaths[m.ToLower() + "path"] + s + "-" + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "SAD" && modpaths.ContainsKey("sadpath"))
            {
                modpath = modpaths[m.ToLower() + "path"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "SED" && modpaths.ContainsKey("sedpath"))
            {
                modpath = modpaths[m.ToLower() + "path"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "SVE" && modpaths.ContainsKey("svepath"))
            {
                modpath = modpaths[m.ToLower() + "path"] + s + lang + ".json";
                if (File.Exists(modpath))
                    l = lang;
                if (!File.Exists(modpath))
                    l = "default";
            }
            if (m == "TLV" && modpaths.ContainsKey("tlvpath"))
            {
                s = div + "Data" + div;
                modpath = modpaths[m.ToLower() + "path"] + s + lang;
                if (Directory.Exists(modpath))
                    l = lang;
                if (!Directory.Exists(modpath))
                    l = "default";
            }
            l = (l == "en") ? "default" : l;
            string filepath = helper.DirectoryPath + div + "i18n" + div + l + ".json";
            try
            {
                foreach (var line in File.ReadLines(filepath))
                {
                    string file = line.Trim();
                    file = file.Replace("\": \"", ":");
                    file = file.Replace("\"", "");
                    file = file.Replace(",", "");
                    int a1 = file.IndexOf(":");
                    int b2 = file.Length - file.IndexOf(":");
                    string word = "";
                    if (file.IndexOf(":") != -1)
                        word = file.Remove(a1, b2);
                    if (word == t)
                    {
                        string translation = file.Remove(0, a1 + 1);
                        int h = translation.Length - t.Length;
                        if (translation.Length > 0)
                            output = translation;
                        if (translation.Length == 0)
                            output = "no translation";
                        if (translation.Length < 0)
                            WriteText("Error.json", "This Translation has a bad format: " + line, false);
                    }
                }
            }
            catch (FileNotFoundException)
            {
                WriteText("Error.json", "The specified file was not found in: " + filepath, true);
                return output;
            }
            return output;
        }
        public static string SortString(string input)
        {
            char[] characters = input.ToUpper().ToArray();
            Array.Sort(characters);
            return new string(characters);
        }
        public static string Names(string villager, string type)
        {
            string output = "";
            lang = LocalizedContentManager.CurrentLanguageCode.ToString();
            lang = (lang == "de" || lang == "en" || lang == "es" || lang == "fr" || lang == "hu" || lang == "it" || lang == "ja" || lang == "ko" || lang == "pt" || lang == "ru" || lang == "tr" || lang == "zh") ? lang : "en";
            if (villager == "Bachelorettes" && type == "Gender")
                output = bachelorettesGender;
            else if (villager == "Bachelors" && type == "Gender")
                output = bachelorsGender;
            else if (villager == "Player" && type == "Gender")
                output = Game1.player.IsMale ? "Male" : "Female";
            else if (villager == "Player" && type == "Name")
                output = Game1.player.Name;
            else if (villager == "Spouse" && (type == "Gender" || type == "Name"))
                output = Game1.player.spouse != "" && villagers.ContainsKey(Game1.player.spouse + type) ? villagers[Game1.player.spouse + type] : output;
            else if (type == "Gender")
                output = villagers[villager + type];
            if (type != "Gender" && villager != "Player" && villager != "Spouse")
            {
                if (villager != "Wizard" && villagers[villager + type] == "" && villagers[villager + "Vanilla" + type] != "" && villagers[villager + "Gender"] == villagers[villager + "VanillaGender"])
                    output = villagers[villager + "Vanilla" + type];
                else if (villager != "Wizard" && villagers[villager + type] == "" && villagers[villager + "Genderbent" + type] != "" && villagers[villager + "Gender"] != villagers[villager + "VanillaGender"])
                    output = villagers[villager + "Genderbent" + type];
                else if (villager != "Wizard" && villagers[villager + type] == "" && villagers[villager + "Vanilla" + type] == "" && lang == "en")
                    output = languagenames[villager + villagers[villager + "Gender"] + type + lang];
                else if ((villager != "Wizard" || (villager == "Wizard" && !helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))) && villagers[villager + type] == "" && villagers[villager + "Vanilla" + type] == "" && lang == "en")
                    output = languagenames[villager + villagers[villager + "Gender"] + type + lang];
                else if ((villager != "Wizard" || (villager == "Wizard" && !helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))) && villagers[villager + type] == "" && villagers[villager + "Vanilla" + type] == "" || (lang != "en" && lang != "" && villagers[villager + "HasMultilanguageName"] == "Yes"))
                    output = languagenames[villager + villagers[villager + "Gender"] + type + lang];
                else if (villager == "Wizard" && villagers[villager + type] == "" && (villagers["RazolynSprite"] == "No" || (villagers[villager + "Gender"] == "Male" && villagers["RazolynSprite"] == "Yes")) && helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                    output = languagenames[villager + villagers[villager + "Gender"] + type + "es"];
                else if (villager == "Wizard" && villagers[villager + type] == "" && villagers[villager + "Gender"] == "Female" && villagers["RazolynSprite"] == "Yes" && helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
                    output = languagenames["RazolynName" + lang];
                else if (villagers[villager + type] != "")
                    output = villagers[villager + type];
            }
            if (type != "Gender" && villagers[villager + "HasMultilanguageName"] == "Yes" && languagenames.ContainsKey(villager + villagers[villager + "Gender"] + lang))
            {
                if (type != "Name" && type != "Profession")
                {
                    if (villagers[villager + "Gender"] == villagers[villager + "VanillaGender"])
                        output = villagers[villager + "Vanilla" + type];
                    else if (villagers[villager + "Gender"] != villagers[villager + "VanillaGender"])
                        output = villagers[villager + "Genderbent" + type];
                }
                if (type == "Name" && languagenames[villager + type] == "")
                {
                    if (villager != "Wizard" || (villager == "Wizard" && villagers["RazolynSprite"] == "No" && !helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP")))
                        output = languagenames[villager + villagers[villager + "Gender"] + type + lang];
                    else if (villager == "Wizard" && villagers["RazolynSprite"] == "No" && helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                        output = languagenames[villager + villagers[villager + "Gender"] + type + lang];
                    else if (villager == "Wizard" && villagers["RazolynSprite"] == "Yes" && helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
                        output = languagenames["RazolynName" + lang];
                }
                if (type == "Profession")
                    output = languagenames["Professor" + villagers[villager + "Gender"] + lang];
                if (villager != "Bachelorettes" && villager != "Bachelors" && villager != "Player" && villager != "Spouse")
                {
                    if (villagers[villager + "HasMultilanguageName"] == "No")
                        output = villagers.ContainsKey(villager + type) && villagers[villager + type] != "" ? villagers[villager + type] : output;
                    if (villagers[villager + "HasMultilanguageName"] == "Yes" && type != "Name" && type != "Profession")
                        output = villagers.ContainsKey(villager + type) && villagers[villager + type] != "" ? languagenames[villager + villagers[villager + "Gender"] + type + lang] : output;
                    if (villagers[villager + "HasMultilanguageName"] == "Yes" && type == "Name")
                        output = villagers.ContainsKey(villager + type) && languagenames[villager + type] != "" ? languagenames[villager + villagers[villager + "Gender"] + type + lang] : output;
                }
            }
            if (villagers.ContainsKey(villager + type))
                villagers[villager + type] = output;
            if (villagers.ContainsKey(villager + "Fay" + type))
                villagers[villager + "Fay" + type] = output;
            if (villagers.ContainsKey(villager + "Silvian" + type))
                villagers[villager + "Silvian" + type] = output;
            if (villagers.ContainsKey(villager + "Sprite" + type))
                villagers[villager + "Sprite" + type] = output;
            if (villagers.ContainsKey(villager + "Tod" + type))
                villagers[villager + "Tod" + type] = output;
            return output;
        }
        public static string Words(string input)
        {
            string tokenerror = "";
            if (input[^2..] == "*V")
            {
                input = input[..^2];
                tokenerror = "Villager";
            }
            if (input[^2..] == "*W")
            {
                input = input[..^2];
                tokenerror = "Word";
            }
            bool aerobicgroup = false;
            bool allAerobicMale = true;
            bool allMale = true;
            bool female = false;
            bool tr = false;
            bool varinv = false;
            bool isvillager = false;
            int nt = 0;
            int va = 0;
            int vi = 0;
            int van = 0;
            int vin = 0;
            List<string> variableslist = new() { "A", "D", "E", "F", "I", "L", "M", "N", "O", "R", "S", "Ú", "U", "V", "W", "AF", "AL", "AS", "AU", "CN", "DF", "DL", "DS", "DU", "AF", "EL", "ES", "EN", "EU", "FI", "FL", "FN", "FO", "FS", "FU", "FÚ", "IL", "IS", "IU", "LN", "LR", "LS", "LU", "LV", "LW", "MS", "NP", "NQ", "NS", "NT", "OL", "OS", "OU", "RS", "SU", "SÚ", "SV", "SW", "UL", "UÚ", "UW", "ALS", "ASU", "DLS", "DSU", "ELS", "ESU", "ILS", "IPS", "ISU", "LNS", "LOS", "LRS", "LSU", "LSV", "LSW", "NPS", "OSU", "SUÚ", "SUV", "SUW" };
            List<string> vars = new() { "Name", "Nickname", "Longname", "Firstname" };
            List<string> aeroGr = new() { "Caroline", "Emily", "Jodi", "Marnie", "Robin" };
            List<string> mods = new() { "AAD", "CFD", "DCA", "DJO", "FDE", "LFL", "MMO", "RAM", "RAZ", "SAD", "SED", "SV", "SVE", "TLV" };
            string aerobicvillager = "";
            string bind = "";
            string couple = "";
            string doTrim = "Name";
            string gender = "Female";
            string gender2 = "Female";
            string mod = "";
            string output = "";
            string output2 = "";
            string outputv = "";
            string language = "";
            string player = "";
            string spouse = "";
            string variables = "";
            string variables2 = "";
            string villager = "";
            string preoutput = "";
            string word = "";
            playerGender = (Game1.player.IsMale) ? "Male" : "Female";
            playerName = Game1.player.Name;
            spouseGender = (Game1.player.spouse != null && villagers.ContainsKey(Game1.player.spouse + "Gender")) ? villagers[Game1.player.spouse + "Gender"] : "";
            spouseName = (Game1.player.spouse != null && villagers.ContainsKey(Game1.player.spouse + "Name")) ? villagers[Game1.player.spouse + "Name"] : "";
            lang = LocalizedContentManager.CurrentLanguageCode.ToString();
            lang = (lang == "" || lang == "de" || lang == "en" || lang == "es" || lang == "fr" || lang == "hu" || lang == "it" || lang == "ja" || lang == "ko" || lang == "pt" || lang == "ru" || lang == "tr" || lang == "zh") ? lang : "en";
            if (input != null)
            {
                int posvill = 0;
                if (input.Contains(".."))
                    WriteText("Errors.json", "Bad format on token: {{" + tokenerror + ":" + input + "}}", true);
                List<string> tokens = input.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries).ToList();

                for (int i = 1; i < tokens.Count; i++)
                {
                    if (tokens[i].Contains("F"))
                    {
                        female = true;
                        tokens[i] = !mods.Contains(tokens[i]) ? Regex.Replace(tokens[i], "F", "") : tokens[i];
                    }
                    if (mods.Contains(tokens[i]))
                    {
                        mod = tokens[i];
                        tokens.RemoveAt(i);
                    }
                }
                List<string> tk = tokens.ToList();
                word = (words.Contains(tokens[0]) || tokens[0] == "Gender") ? tokens[0] : word;
                if (!words.Contains(tokens[0]) && tokens[0] != "Gender" && tokens[0] != "Marriage")
                {
                    if (villagers.ContainsKey(tokens[0] + "Gender") || villagers.ContainsKey(tokens[0][1..] + "Gender"))
                        vin++;
                    else if (variableslist.Contains(SortString(tokens[0])) || variableslist.Contains(SortString(tokens[0])[1..]))
                        van++;
                    else
                        WriteText("Errors.json", "That Word isn't implemented on Token: {{" + tokenerror + ":" + input + "}}", true);
                }
                if (vin != 0)
                {
                    if (villager != "Governor" && villager != "Grandpa" && villager != "Wizard")
                    {
                        isvillager = true;
                        outputv = Villagers(input + "*W");
                        goto outputvillager;
                    }
                    if (tokens[0] == villager && (villager == "Governor" || villager == "Grandpa" || villager == "Wizard") && tokens.Count == 2)
                    {
                        if (!villagers.ContainsKey(tokens[1] + "Gender"))
                        {
                            isvillager = true;
                            outputv = Villagers(input + "*W");
                            goto outputvillager;
                        }
                    }
                    if (tokens[0] == villager && (villager == "Governor" || villager == "Grandpa" || villager == "Wizard") && tokens.Count == 3)
                    {
                        if (!villagers.ContainsKey(tokens[1] + "Gender") && !villagers.ContainsKey(tokens[2] + "Gender"))
                        {
                            isvillager = true;
                            outputv = Villagers(input + "*W");
                            goto outputvillager;
                        }
                    }
                }
                for (int i = 1; i < tokens.Count; i++)
                {
                    bool villinv = false;
                    if (int.TryParse(tokens[i], out _))
                    {
                        nt = Convert.ToInt32(tokens[i]);
                        tr = true;
                    }
                    tokens[i] = (tokens[i].Length > 1) ? char.ToUpper(tokens[i][0]) + tokens[i][1..] : tokens[i].ToUpper();
                    doTrim = (vars.Contains(tokens[i])) ? tokens[i] : doTrim;
                    if (tokens[i] != "" && tokens[i].IndexOf("!") == -1 && !aerobicgroup)
                    {
                        if (variableslist.Contains(SortString(tokens[i])))
                            variables = (tokens[i] != "UL") ? SortString(tokens[i]) : tokens[i];
                        if (villagers.ContainsKey(tokens[i] + "Gender"))
                            villager = tokens[i];
                        if (tokens[i] == "AerobicGroup")
                            aerobicgroup = true;
                        if (!variableslist.Contains(SortString(tokens[0])) || !villagers.ContainsKey(tokens[i] + "Gender") || !words.Contains(tokens[0]) || tokens[0] != "Gender")
                            va++;
                        if (villagers.ContainsKey(tokens[i] + "Gender") || tokens[i] == "AerobicGroup")
                        {
                            posvill = i;
                            vi++;
                        }
                    }
                    if (tokens[i] != "" && aerobicgroup)
                    {
                        if (variableslist.Contains(SortString(tokens[i])))
                            variables = (tokens[i] != "UL") ? SortString(tokens[i]) : tokens[i];
                        if (villagers.ContainsKey(tokens[i] + "Gender"))
                            aerobicvillager = tokens[i];
                        if (!variableslist.Contains(SortString(tokens[0])) || !villagers.ContainsKey(tokens[i] + "Gender") || !words.Contains(tokens[0]) || tokens[0] != "Gender")
                            va++;
                        if (villagers.ContainsKey(tokens[i] + "Gender"))
                            vi++;
                    }
                    if (tokens[i] != "" && tokens[i].IndexOf("!") != -1)
                    {
                        if (variableslist.Contains(SortString(tokens[i])[1..]))
                        {
                            varinv = tokens[i].IndexOf("!") != -1 ? true : false;
                            tokens[i] = Regex.Replace(tokens[i], "!", "");
                            variables = (tokens[i] != "UL") ? SortString(tokens[i]) : tokens[i];
                        }
                        if (tokens[i].Length > 1)
                            if (villagers.ContainsKey(tokens[i][1..] + "Gender") || tokens[1] == "!Player" || tokens[1] == "!Spouse")
                            {
                                villinv = tokens[i].IndexOf("!") != -1 ? true : false;
                                tokens[i] = Regex.Replace(tokens[i], "!", "");
                                villager = tokens[i];
                            }
                        if (!variableslist.Contains(SortString(tokens[0])) || !variableslist.Contains(SortString(tokens[0])[1..]) || !villagers.ContainsKey(tokens[i] + "Gender") || !villagers.ContainsKey(tokens[i][1..] + "Gender") || !words.Contains(tokens[0]) || tokens[0] != "Gender")
                            va++;
                        if (villagers.ContainsKey(tokens[i] + "Gender") || villagers.ContainsKey(tokens[i][1..] + "Gender"))
                            vi++;
                    }
                    if (villager != "" && !aerobicgroup)
                    {
                        string gen = (villager != "Player" && villager != "Spouse" && gender == "Female") ? gen = villagers[villager + "Gender"] :
                           (villager == "Player" && gender == "Female") ? gen = playerGender : 
                           (villager == "Spouse" && gender == "Female") ? gen = spouseGender : 
                           (gender == "Male") ? "Male" : gender;
                        gender = !villinv && gen == "Female" ? "Female" :
                            villinv && gen == "Female" ? "Male" :
                            !villinv && gen == "Male" ? "Male" :
                            villinv && gen == "Male" ? "Female" : gen;
                        allMale = (villagers[villager + "Gender"] == "Male") && allMale ? true : false;
                    }
                    player = (tokens[i] == "Player") ? playerName : player;
                    spouse = (tokens[i] == "Spouse") ? spouseName : spouse;
                    if (tokens[i] == "len" || tokens[i] == "les" || tokens[i] == "lde" || tokens[i] == "lhu" || tokens[i] == "lfr" || tokens[i] == "lit" || tokens[i] == "lko" || tokens[i] == "ljp" || tokens[i] == "lpt" || tokens[i] == "lru" || tokens[i] == "ltr" || tokens[i] == "lzh")
                    {
                        language = tokens[i][1..];
                    }
                    if (posvill != 0 && i > posvill && !villagers.ContainsKey(tokens[i] + "Gender") && tokens[i] != "AerobicGroup" && tk[i].Length == 1)
                        preoutput = tk[i];
                }
                if (mod == "")
                {
                    WriteText("ModToken.json", "Word Token without Mod: {{" + tokenerror + ":" + input + "}}, mod: " + mod, false);
                    mod = "SV";
                }
                lang = (language != "") ? language : lang;
                gender = (varinv && gender == "Female") ? "Male" :
                    (varinv && gender == "Male") ? "Female" : gender;
                if (aerobicgroup)
                {
                    if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                    {
                        aeroGr.AddRange(aerobicGroupSVE);
                    }
                    if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
                    {
                        aeroGr.Remove("Robin");
                        aeroGr.AddRange(aerobicGroupRAM);
                        aeroGr.Sort();
                    }
                    if (aerobicvillager != "" && aeroGr.IndexOf(aerobicvillager) != -1)
                        aeroGr.Remove(aerobicvillager);
                    foreach (string a in aeroGr)
                    {
                        gender = (gender == "Female" && villagers[a + "Gender"] == "Female") ? "Female" : "Male";
                        allAerobicMale = villagers[a + "Gender"] == "Male" && allAerobicMale ? true : false;
                    }
                    WriteText("TestVillager.json", "AerobicGroupGender: " + gender, false);
                }
                if (va != 0 && van != 0)
                    WriteText("Errors.json", "This Variable: " + variables + ", isn't implemented on Token: {{" + tokenerror + ":" + input + "}}", true);
                if (va == 0 && van != 0)
                    WriteText("Errors.json", "The Variable is on the wrong place on Token: {{" + tokenerror + ":" + input + "}}", true);
                if (vi == 0 && player == "" && spouse == "")
                {
                    if (vin == 0)
                        WriteText("Errors.json", "Theres no Villager on Token: Word:" + input + "}}", true);
                    else if (vin != 0 && isvillager)
                        WriteText("Errors.json", "The Villager must be on second place on Token: {{" + tokenerror + ":" + input + "}}", true);
                }
                if (female && !allAerobicMale)
                    gender = "Female";
                word = (variables.IndexOf("R") != -1 && helper.ModRegistry.IsLoaded("misscoriel.razolyn")) ? "Sorcerer" :
                    (variables.IndexOf("V") != -1 && helper.ModRegistry.IsLoaded("Fonz.Ram")) ? "Uncle" :
                    (variables.IndexOf("W") != -1) ? "Man" : word;
                variables = Regex.Replace(variables, "R", "");
                variables = Regex.Replace(variables, "V", "");
                variables = Regex.Replace(variables, "W", "");
                if (word == "Marriage")
                {
                    couple = (playerGender == "Female" && gender == "Female") || (playerGender == "Male" && gender == "Male") ? "Sam" :
                        (playerGender == "Female" && gender == "Male") || (playerGender == "Male" && gender == "Female") ? "Dif" : couple;
                }
                if (gender != "")
                {
                    if (!aerobicgroup)
                    {
                        bool latinstring = false;
                        bool apt = false;
                        bool spc = false;
                        output = ((gender == "Female" || gender == "Male") && words.Contains(word) && word != "Marriage") ? Translate(word + gender, mod) :
                           ((gender == "Female" || gender == "Male") && words.Contains(word) && word == "Marriage") ? Translate(word + couple, mod) : output;
                        output = (output.Contains("no translation")) ? "­­­\u00AD" : output;
                        if (word == "Parents")
                        {
                            apt = Translate("Parents" + "Female", mod).ToString().Contains('\'', StringComparison.CurrentCulture);
                            spc = Translate("Parents" + "Female", mod).ToString().Contains(' ', StringComparison.CurrentCulture);
                            latinstring = Encoding.UTF8.GetByteCount(Translate("Parents" + "Female", mod)) / Translate("Parents" + "Female", mod).Length == 1;
                        }
                        output = (spc && latinstring && word == "Parents" && output != "" && gender == "Male" && allMale) ? Translate("Parents" + "Female", mod).ToString()[..Translate("Parents" + "Female", mod).ToString().IndexOf(" ")] + " " + Translate("Dad" + gender, mod) : output;
                        output = (apt && latinstring && word == "Parents" && output != "" && gender == "Male" && allMale && Translate("Parents" + "Female", mod).ToString().Contains('\'', StringComparison.CurrentCulture)) ? output + "'s" :
                            (latinstring && word == "Parents" && output != "" && gender == "Male" && allMale) ? output + "s" : output;
                    }
                    if (aerobicgroup)
                    {
                        output = ((gender == "Female" || (gender == "Male" && allAerobicMale)) && words.Contains(word) && word != "Marriage") ? Translate(word + gender, mod) : output;
                        if (((gender == "Male" && !allAerobicMale) && words.Contains(word) && word != "Marriage"))
                        {
                            if (word != "He" && variables.Contains('S'))
                            {
                                bind = " " + Translate("And", mod) + " ";
                                gender = "Female";
                                gender2 = "Male";
                                output = Translate(word + gender, mod);
                                output2 = Translate(word + gender2, mod);
                                variables2 = variables;
                            }
                            if (word != "He" && !variables.Contains("S"))
                            {
                                bind = " " + Translate("And", mod) + " ";
                                gender = "Female";
                                gender2 = "Male";
                                output = Translate(word + gender, mod);
                                output2 = Translate(word + gender2, mod);
                                variables2 = variables;
                            }
                            if (word == "He" && !variables.Contains("S"))
                            {
                                bind = " " + Translate("And", mod) + " ";
                                gender = "Female";
                                gender2 = "Male";
                                output = Translate(word + gender, mod);
                                output2 = Translate(word + gender2, mod);
                                variables2 = variables;
                            }
                            if (word == "He" && variables.Contains("S"))
                                output = Translate(word + gender, mod);
                        }
                        bind = (bind.Contains("no translation")) ? "­­­\u00AD" : bind;
                        output = (output.Contains("no translation")) ? "­­­\u00AD" : output;
                        output2 = (output2.Contains("no translation")) ? "­­­\u00AD" : output2;
                    }
                    if (word == "Gender" && lang == "es")
                    {
                        output = (gender == "Female" && variables == "IPS") ? "ita\u00AD" :
                            (gender == "Female" && variables == "NPS") ? "a\u00AD" :
                            (gender == "Female" && (variables != "IPS" || variables != "NPS")) ? "a" :
                            (gender == "Male" && (variables == "I" || variables == "N" || variables == "CN" || variables == "EN" || variables == "NQ" || variables == "NP" || variables == "NT")) ? "" :
                            (gender == "Male" && (variables == "IPS" || variables == "NPS")) ? "\u00AD" :
                            (gender == "Male" && (variables.IndexOf("I") == -1 || variables.IndexOf("N") == -1)) ? "o" : " ";
                        output = (variables == "CN") ? output + "," :
                            (variables == "EN") ? output + "!" :
                            (variables == "NP") ? output + "." :
                            (variables == "NQ") ? output + "?" :
                            (variables == "NT") ? output + "'" : output;
                        output = preoutput + output;
                    }
                    output = (lang == "es" && word == "He" && gender == "Male" && variables == "S") ? Regex.Replace(output, "É", "E") : output;
                    output = (lang == "es" && word == "Merman" && gender == "Male" && variables == "S") ? Regex.Replace(output, "ó", "o") : output;
                    output2 = (lang == "es" && word == "He" && gender2 == "Male" && variables2 == "S") ? Regex.Replace(output2, "É", "E") : output2;
                    output2 = (lang == "es" && word == "Merman" && gender2 == "Male" && variables2 == "S") ? Regex.Replace(output2, "ó", "o") : output2;
                }
                bool wordok = words.Contains(word) || languagenames.ContainsValue(output) || word == "Gender";
                bool variablesok = variables.IndexOf("A") != -1 || variables.IndexOf("D") != -1 || variables.IndexOf("E") != -1 || variables.IndexOf("I") != -1 || variables.IndexOf("L") != -1 || variables.IndexOf("M") != -1 || variables.IndexOf("N") != -1 || variables.IndexOf("O") != -1 || variables.IndexOf("S") != -1 || variables.IndexOf("U") != -1 || variables.IndexOf("Ú") != -1;
                if (output != "" && variables != "" && wordok && variablesok)
                {
                    bool hU = false;
                    output = (variables.IndexOf("L") != -1 && variables != "LU" && variables != "UL") ? output.ToLower() :
                        (variables == "LU" && gender == "Female") ? output[..1].ToLower() + output[1..] :
                        (variables == "UL") ? output[..1] + output[1..].ToLower() : output;
                    hU = variables.IndexOf("U") != -1 && variables != "LU" && variables != "UL" ? true : false;
                    variables = (variables != "LU" && variables != "UL") ? Regex.Replace(variables, "L", "") : variables;
                    variables = (variables != "LU" && variables != "UL") ? Regex.Replace(variables, "U", "") : variables;
                    output = (lang == "en" && variables.IndexOf("S") != -1 && output[^1..] != "s" && word != "Gentleman" && word != "Man") ? output + "s" :
                        (lang == "en" && variables.IndexOf("S") != -1 && output[^1..] == "s") ? output + "es" :
                        (lang == "en" && variables.IndexOf("S") != -1 && word == "Man") ? Regex.Replace(output, "a", "e") :
                        (lang == "en" && gender == "Male" && variables.IndexOf("S") != -1 && word == "Gentleman") ? Regex.Replace(output, "a", "e") :
                        (lang == "en" && gender == "Male" && variables.IndexOf("S") != -1 && word == "Merman") ? Regex.Replace(output, "a", "e") :
                        (lang == "en" && gender == "Female" && variables.IndexOf("S") != -1 && output[^1..] == "y") ? Regex.Replace(output, "y", "i") + "es" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "A") ? "ana" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "AS") ? "anas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "AS") ? output[..^1] + "anas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "AS") ? output + "anas" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "A") ? "án" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "AS") ? "anes" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "AS") ? output[..^1] + "anes" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "AS") ? output + "anes" :
                        (lang == "es" && word == "Gender" && gender == "Male" && (variables == "E" || variables == "M")) ? "e" :
                        (lang == "es" && word == "Gender" && gender == "Male" && (variables == "ES" || variables == "IS" || variables == "MS")) ? "es" :
                        (lang == "es" && gender == "Female" && variables == "ES") ? output + "s" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && (variables == "ES" || variables == "IS" || variables == "MS")) ? output[..^1] + "es" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && (variables == "ES" || variables == "IS" || variables == "MS")) ? output + "es" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "M") ? "esa" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "MS") ? "esas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "MS") ? output[..^1] + "esas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "MS") ? output + "esas" :
                        (lang == "es" && word == "Gender" && gender == "Female" && (variables == "D" || variables == "I")) ? "ita" :
                        (lang == "es" && word == "Mr" && gender == "Female" && variables == "I") ? output[..^1] + "ta" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && (variables == "D" || variables == "I")) ? output[..^1] + "ita" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && (variables == "D" || variables == "I")) ? output + "ita" :
                        (lang == "es" && word == "Gender" && gender == "Female" && (variables == "DS" || variables == "IS")) ? "itas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && (variables == "DS" || variables == "IS")) ? output[..^1] + "itas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && (variables == "DS" || variables == "IS")) ? output + "itas" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "D") ? "ito" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "D") ? output[..^1] + "ito" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "D") ? output + "ito" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "DS") ? "itos" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "DS") ? output[..^1] + "itos" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "DS") ? output + "itos" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "O") ? "ona" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "OS") ? "onas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "OS") ? output[..^1] + "onas" :
                        (lang == "es" && word != "Gender" && gender == "Female" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "OS") ? output + "onas" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "O") ? "ón" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "OS") ? "ones" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && variables == "OS") ? output[..^1] + "ones" :
                        (lang == "es" && word != "Gender" && gender == "Male" && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u") && variables == "OS") ? output + "ones" :
                        (lang == "es" && gender == "Female" && variables.IndexOf("S") != -1 && word == "Actor") ? Regex.Replace(output, "z", "c") + "es" :
                        (lang == "es" && word == "He" && gender == "Male" && variables == "S") ? output + "los" :
                        (lang == "es" && word == "The" && gender == "Male" && variables == "S") ? "Los" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "Ú") ? "una" :
                        (lang == "es" && word == "Gender" && gender == "Female" && variables == "SÚ") ? "unas" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "Ú") ? "ún" :
                        (lang == "es" && word == "Gender" && gender == "Male" && variables == "SÚ") ? "unos" :
                        (lang == "es" && variables.IndexOf("S") != -1 && (output[^1..] == "a" || output[^1..] == "e" || output[^1..] == "i" || output[^1..] == "o" || output[^1..] == "u") && (variables != "AS" && variables != "DS" && variables != "ES" && variables != "IS" && variables != "MS" && variables != "OS" && variables != "IPS" && variables != "NPS") || (word == "Gender" && (variables.IndexOf("NS") != -1 || variables == "S") && variables != "IPS" && variables != "NPS")) ? output + "s" :
                        (lang == "es" && variables.IndexOf("S") != -1 && (output[^1..] != "a" || output[^1..] != "e" || output[^1..] != "i" || output[^1..] != "o" || output[^1..] != "u" || output[^1..] != "s") && (variables != "AS" && variables != "DS" && variables != "ES" && variables != "IS" && variables != "MS" && variables != "NS" && variables != "OS" && variables != "IPS" && variables != "NPS")) ? output + "es" : output;
                    output = (hU) ? output.ToUpper() : output;
                }
                if (output2 != "" && variables2 != "" && (words.Contains(word) || languagenames.ContainsValue(output2)) && (variables2.IndexOf("A") != -1 || variables2.IndexOf("D") != -1 || variables2.IndexOf("E") != -1 || variables2.IndexOf("I") != -1 || variables2.IndexOf("L") != -1 || variables2.IndexOf("M") != -1 || variables2.IndexOf("N") != -1 || variables2.IndexOf("O") != -1 || variables2.IndexOf("S") != -1 || variables2.IndexOf("U") != -1 || variables2.IndexOf("Ú") != -1))
                {
                    bool hL = false;
                    bool hU = false;
                    hL = variables2.IndexOf("L") != -1 && variables2 != "LU" && variables2 != "UL" ? true : false;
                    hU = variables2.IndexOf("U") != -1 && variables2 != "LU" && variables2 != "UL" ? true : false;
                    variables2 = (variables2 != "LU" && variables2 != "UL") ? Regex.Replace(variables2, "L", "") : variables2;
                    variables2 = (variables2 != "LU" && variables2 != "UL") ? Regex.Replace(variables2, "U", "") : variables2;
                    output2 = (lang == "en" && variables2.IndexOf("S") != -1 && output2[^1..] != "s" && word != "Gentleman" && word != "He" && word != "Man") ? output2 + "s" :
                        (lang == "en" && variables2.IndexOf("S") != -1 && word == "He") ? "They" :
                        (lang == "en" && variables2.IndexOf("S") != -1 && output2[^1..] == "s") ? output2 + "es" :
                        (lang == "en" && variables2.IndexOf("S") != -1 && word == "Man") ? Regex.Replace(output2, "a", "e") :
                        (lang == "en" && gender2 == "Male" && variables2.IndexOf("S") != -1 && word == "Gentleman") ? Regex.Replace(output2, "a", "e") :
                        (lang == "en" && gender2 == "Male" && variables2.IndexOf("S") != -1 && word == "Merman") ? Regex.Replace(output2, "a", "e") :
                        (lang == "en" && gender2 == "Female" && variables2.IndexOf("S") != -1 && output2[^1..] == "y") ? Regex.Replace(output2, "y", "i") + "es" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "AS") ? output2[..^1] + "anas" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "AS") ? output2 + "anas" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "AS") ? output2[..^1] + "anes" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "AS") ? output2 + "anes" :
                        (lang == "es" && gender2 == "Female" && variables2 == "ES") ? output2 + "s" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && (variables2 == "ES" || variables2 == "IS" || variables2 == "MS")) ? output2[..^1] + "es" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && (variables2 == "ES" || variables2 == "IS" || variables2 == "MS")) ? output2 + "es" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "MS") ? output2[..^1] + "esas" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "MS") ? output2 + "esas" :
                        (lang == "es" && word == "Mr" && gender2 == "Female" && variables2 == "I") ? output2[..^1] + "ta" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && (variables2 == "D" || variables2 == "I")) ? output2[..^1] + "ita" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && (variables2 == "D" || variables2 == "I")) ? output2 + "ita" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && (variables2 == "DS" || variables2 == "IS")) ? output2[..^1] + "itas" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && (variables2 == "DS" || variables2 == "IS")) ? output2 + "itas" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "D") ? output2[..^1] + "ito" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "D") ? output2 + "ito" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "DS") ? output2[..^1] + "itos" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "DS") ? output2 + "itos" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "OS") ? output2[..^1] + "onas" :
                        (lang == "es" && gender2 == "Female" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "OS") ? output2 + "onas" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && variables2 == "OS") ? output2[..^1] + "ones" :
                        (lang == "es" && gender2 == "Male" && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u") && variables2 == "OS") ? output2 + "ones" :
                        (lang == "es" && gender2 == "Female" && variables2.IndexOf("S") != -1 && word == "Actor") ? Regex.Replace(output2, "z", "c") + "es" :
                        (lang == "es" && word == "He" && gender2 == "Male" && variables2 == "S") ? output2 + "los" :
                        (lang == "es" && word == "The" && gender2 == "Male" && variables2 == "S") ? "Los" :
                        (lang == "es" && variables2.IndexOf("S") != -1 && (output2[^1..] == "a" || output2[^1..] == "e" || output2[^1..] == "i" || output2[^1..] == "o" || output2[^1..] == "u") && (variables2 != "AS" && variables2 != "DS" && variables2 != "ES" && variables2 != "IS" && variables2 != "MS" && variables2 != "OS" && variables2 != "IPS" && variables2 != "NPS") || (word == "gender2" && (variables2.IndexOf("NS") != -1 || variables2 == "S") && variables2 != "IPS" && variables2 != "NPS")) ? output2 + "s" :
                        (lang == "es" && variables2.IndexOf("S") != -1 && (output2[^1..] != "a" || output2[^1..] != "e" || output2[^1..] != "i" || output2[^1..] != "o" || output2[^1..] != "u" || output2[^1..] != "s") && (variables2 != "AS" && variables2 != "DS" && variables2 != "ES" && variables2 != "IS" && variables2 != "MS" && variables2 != "NS" && variables2 != "OS" && variables2 != "IPS" && variables2 != "NPS")) ? output2 + "es" : output2;
                    bind = (hL) ? bind.ToLower() : (hU) ? bind.ToUpper() : bind;
                    output2 = (hL) && variables2 != "LU" && variables2 != "UL" ? output2.ToLower() :
                        (variables2 == "LU" && gender2 == "Female") ? output2[..1].ToLower() + output2[1..] :
                        (variables2 == "UL") ? output2[..1] + output2[1..].ToLower() : output2;
                    output2 = (!hU) ? output2.ToLower() : output2;
                    output2 = (hU) ? output2.ToUpper() : output2;
                }
                if (output2 != "")
                    output = output + bind + output2;
                if (nt > 0 && tr && output != "")
                {
                    nt = (output.Length <= nt) ? 1 : nt;
                    output = output[..nt];
                }
                else if (nt < 0 && tr && output != "")
                {
                    nt = (output.Length <= -nt) ? 1 : -nt;
                    output = output[^nt..];
                }
            }
        outputvillager:
            if (isvillager)
                output = outputv;
            return output;
        }
        public static string VillagerMods(string input)
        {
            string output = "";
            if (input != "Wizard" || input != "Magnus")
            {
            if (dacvillagers.Contains(input) && helper.ModRegistry.IsLoaded("Nachona.DateableCaroline"))
                output += "DAC";
            if (dajvillagers.Contains(input) && helper.ModRegistry.IsLoaded("Moralle.DatableJodi"))
                output += "DAJ";
            if (lflvillagers.Contains(input) && helper.ModRegistry.IsLoaded("mush.loveydovey"))
                output += "LFL";
            if (mmovillagers.Contains(input) && helper.ModRegistry.IsLoaded("Yoshimax.MarryMorris"))
                output += "MMO";
            if (ramvillagers.Contains(input) && helper.ModRegistry.IsLoaded("Fonz.Ram"))
                output += "RAM";
            if (svevillagers.Contains(input) && helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                output += "SVE";
            }
            if (input == "Wizard" || input == "Magnus")
            {
                if (razvillagers.Contains(input) && helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
                    output = "RAZ";
                if (lflvillagers.Contains(input) && helper.ModRegistry.IsLoaded("mush.loveydovey"))
                    output = "LFL";
                if (svevillagers.Contains(input) && helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                    output = "SVE";
            }
            return output;
        }
        public static string Villagers(string input)
        {
            string tokenerror = "";
            if (input[^2..] == "*V")
            {
                input = input[..^2];
                tokenerror = "Villager";
            }
            if (input[^2..] == "*W")
            {
                input = input[..^2];
                tokenerror = "Word";
            }
            int numTrim = 0;
            bool modstat = false;
            bool pl = false;
            bool sp = false;
            bool pt = false;
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            string hdmod = "";
            string smod = "";
            string mod2 = "";
            string prename = "";
            string output = "";
            string type = "";
            string type2 = "";
            string type3 = "";
            string villager = "";
            string postvillager = "";
            string name = "";
            string prefix = "";
            string sufix = "";
            string mod = "";
            string otherfolder = "";
            string vmods = "";
            List<string> variableslist = new() { "AS", "FN", "FNL", "FNU", "G", "GL", "GU", "HDM", "L", "LFN", "LG", "LN", "LNL", "LNU", "LNN", "LPR", "LVG", "LVN", "MD", "N", "NL", "NN", "NNL", "NNU", "NU", "P", "PP", "PHD", "PR", "PRL", "PRU", "PV", "S", "SC", "SP", "SV", "U", "UFN", "UG", "ULN", "UN", "UNN", "UPR", "UVG", "UVN", "VG", "VGL", "VGU", "VN", "VNL", "VNU" };
            lang = LocalizedContentManager.CurrentLanguageCode.ToString();
            lang = (lang == "" || lang == "de" || lang == "en" || lang == "es" || lang == "fr" || lang == "hu" || lang == "it" || lang == "ja" || lang == "ko" || lang == "pt" || lang == "ru" || lang == "tr" || lang == "zh") ? lang : "en";
            if (input != null)
            {
                if (input.Contains(".."))
                    WriteText("Errors.json", "Bad format on token: {{" + tokenerror + ":" + input + "}}", true);
                List<string> tokens = input.Split(new char[] { '.' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                if (words.Contains(tokens[0]) && tokens[0] == "Gender" && tokens[0] == "Marriage")
                    if (!villagers.ContainsKey(tokens[0] + "Gender") || !villagers.ContainsKey(tokens[0][1..] + "Gender"))
                        Words(input + "*V");
                if (tokens[0].IndexOf("·") != -1)
                {
                    int indx;
                    indx = (tokens[0].Contains("·") && !tokens[0].Contains("··")) ? tokens[0].Length - tokens[0].IndexOf("·") : tokens[0].Contains("··") ? tokens[0].Length - (tokens[0].IndexOf("·") - 1) : 0;
                    sufix = tokens[0][^indx..];
                    villager = tokens[0][..^indx];
                }
                if (tokens[0].IndexOf("_") != -1)
                {
                    int indx = tokens[0].Length - tokens[0].IndexOf("_");
                    sufix = tokens[0][^indx..];
                    villager = tokens[0][..^indx];
                }
                else if (tokens[0].Contains("Sad"))
                {
                    sufix = tokens[0][^3..];
                    villager = tokens[0][..^3];
                }
                else if (tokens[0].Contains("Shop"))
                {
                    sufix = tokens[0][^4..];
                    villager = tokens[0][..^4];
                }
                else if (tokens[0].Contains("_Vendor"))
                {
                    sufix = tokens[0][^7..];
                    villager = tokens[0][..^7];
                }
                else if (tokens[0].Contains("Vendor"))
                {
                    sufix = tokens[0][^6..];
                    villager = tokens[0][..^6];
                }
                else if (tokens[0].Contains("*"))
                {
                    sufix = "_Theater";
                    villager = tokens[0].Replace("*", "");
                }
                else if (tokens[0].Contains("placeholder"))
                {
                    villager = "";
                    pl = true;
                }
                else if (tokens[0] == "GilSprite" || tokens[0] == "LanceBeach" || tokens[0] == "Player" || tokens[0] == "Ram" || tokens[0] == "ScarlettFake" || tokens[0] == "SophiaJPK" || tokens[0] == "Spouse")
                    villager = tokens[0];
                else if (villagers.ContainsKey(tokens[0] + "VanillaName"))
                    villager = tokens[0];
                if (tokens.Count == 1)
                    type = "Name";
                if (tokens.Count >= 2)
                {
                    if (!variableslist.Contains(tokens[1]) && !int.TryParse(tokens[1], out _))
                        WriteText("Errors.json", "Wrong Variable on Token: {{" + tokenerror + ":" + input + "}}", true);
                    if (tokens[1] == "L" || tokens[1] == "U")
                        type3 = tokens[1];
                    if (int.TryParse(tokens[1], out int n))
                    {
                        type = "Name";
                        numTrim = (n != 0) ? n : numTrim;
                    }
                    if (!int.TryParse(tokens[1], out _) && variableslist.Contains(tokens[1]))
                    {
                        sp = true;
                        type3 = (tokens[1] == "GL" || tokens[1] == "LG" || tokens[1] == "VGL" || tokens[1] == "LVG" || tokens[1] == "FNL" || tokens[1] == "LFN" || tokens[1] == "LNL" || tokens[1] == "NL" || tokens[1] == "NNL" || tokens[1] == "LNN" || tokens[1] == "PRL" || tokens[1] == "LPR" || tokens[1] == "VNL" || tokens[1] == "LVN") ? "L" :
                            (tokens[1] == "GU" || tokens[1] == "UG" || tokens[1] == "VGU" || tokens[1] == "UVG" || tokens[1] == "FNU" || tokens[1] == "UFN" || tokens[1] == "LNU" || tokens[1] == "ULN" || tokens[1] == "NU" || tokens[1] == "UN" || tokens[1] == "NNU" || tokens[1] == "UNN" || tokens[1] == "PRU" || tokens[1] == "UPR" || tokens[1] == "VNU" || tokens[1] == "UVN") ? "U" : type3;
                        type = tokens[1] == "G" || tokens[1] == "GL" || tokens[1] == "GU" || tokens[1] == "LG" || tokens[1] == "UG" ? "Gender" :
                            tokens[1] == "VG" || tokens[1] == "VGL" || tokens[1] == "VGU" || tokens[1] == "LVG" || tokens[1] == "UVG" ? "VanillaGender" :
                            tokens[1] == "FN" || tokens[1] == "FNL" || tokens[1] == "FNU" || tokens[1] == "LFN" || tokens[1] == "UFN" ? "Firstname" :
                            tokens[1] == "LN" || tokens[1] == "LNL" || tokens[1] == "LNU" || tokens[1] == "ULN" ? "Longname" :
                            tokens[1] == "N" || tokens[1] == "NL" || tokens[1] == "NU" || tokens[1] == "LN" || tokens[1] == "UN" ? "Name" :
                            tokens[1] == "NN" || tokens[1] == "NNL" || tokens[1] == "NNU" || tokens[1] == "LNN" || tokens[1] == "UNN" ? "Nickname" :
                            tokens[1] == "PR" || tokens[1] == "PRL" || tokens[1] == "PRU" || tokens[1] == "LPR" || tokens[1] == "UPR" ? "Profession" :
                            tokens[1] == "VN" || tokens[1] == "VNL" || tokens[1] == "VNU" || tokens[1] == "LVN" || tokens[1] == "UVN" ? "VanillaName" :
                            tokens[1];
                        type2 = type == "S" || type == "SP" ? "S" :
                            type == "P" || type == "PP" ? "P" : type2;
                        if (villagers.ContainsKey(villager + "VanillaName"))
                            output = tokens[1] == "L" || tokens[1] == "U" ? villagers[villager + "Name"] : output;
                    }
                }
                if (tokens.Count >= 3)
                {
                    if (tokens[2] != "SVE" && int.TryParse(tokens[2], out int n))
                        numTrim = (n != 0) ? n : numTrim;
                    if (tokens[2] == "SVE" || tokens[2] == "DJ" || tokens[2] == "LFL" || tokens[2] == "RAZ" || tokens[2] == "RSV" || tokens[2] == "RR")
                        mod = tokens[2];
                    if (tokens[2] == "BM")
                        sufix = "Bottom";
                    if (tokens[2] == "CP")
                        sufix = "_Cosplay";
                    if (tokens[2] == "FD")
                        sufix = "_FlowerDance";
                    if (tokens[2] == "JJ")
                        sufix = "_Joja";
                    if (tokens[2] == "MD")
                        vmods = VillagerMods(villager);
                    if (tokens[2] == "MI")
                        otherfolder = "Miscellaneous";
                    if (tokens[2] == "OD")
                        sufix = "_Older" + sufix;
                    if (tokens[2] == "TH")
                        sufix = "_Theater";
                    if (tokens[2] == "TP")
                        sufix = "Top";
                    if (tokens[2] == "WD")
                        sufix = "_Wedding";
                }
                if (tokens.Count >= 4)
                {
                    if (tokens[3] == "BM")
                        sufix = "Bottom";
                    if (tokens[3] == "CP")
                        sufix = "_Cosplay";
                    if (tokens[3] == "FD")
                        sufix = "_FlowerDance";
                    if (tokens[3] == "JJ")
                        sufix = "_Joja";
                    if (tokens[3] == "MD")
                        vmods = VillagerMods(villager);
                    if (tokens[3] == "MI")
                        otherfolder = "Miscellaneous";
                    if (tokens[3] == "OD")
                        sufix = "_Older" + sufix;
                    if (tokens[3] == "TH")
                        sufix = "_Theater";
                    if (tokens[3] == "TP")
                        sufix = "Top";
                    if (tokens[3] == "WD")
                        sufix = "_Wedding";
                }
                if (villager == "LanceBeach")
                {
                    sufix = "_Beach";
                    villager = "Lance";
                }
                if (villager == "Dick")
                    villager = "Willy";
                if (villager == "Gil" && mod == "SVE")
                    mod2 = "SVE";
                if (villager == "GilSprite")
                {
                    mod2 = "SVE";
                    villager = "Gil";
                    postvillager = "Sprite";
                }
                if (villager == "Gunther" && mod == "SVE")
                    mod2 = "SVE";
                if (villager == "GuntherSilvian")
                {
                    mod2 = "SVE";
                    villager = "Gunther";
                }
                if (villager == "Marlon" && mod == "SVE")
                    mod2 = "SVE";
                if (villager == "MarlonFay")
                {
                    mod2 = "SVE";
                    villager = "Marlon";
                }
                if (villager == "Morris" && mod == "SVE")
                    mod2 = "SVE";
                if (villager == "MorrisTod")
                {
                    mod2 = "SVE";
                    villager = "Morris";
                }
                if (villager == "SophiaJPK")
                {
                    villager = "Sophia";
                    sufix = "JPKsprite";
                }
                if (villager == "Ram")
                    villager = "Robin";
                else if (villager == "Robin" && tokens[0] != "Ram" && helper.ModRegistry.IsLoaded("Fonz.Ram"))
                    villager = villagers["VeronicaorRobin"];
                if (villager == "Sandy")
                {
                    modstat = helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP");
                    smod = "SVE";
                }
                if (villager == "ScarlettFake")
                    villager = "Scarlett";
                if (villager == "SeaMonsterKrobus")
                {
                    prename = "SeaMonster";
                    villager = "Krobus";
                }
                if (villagers.ContainsKey(villager + "VanillaName") || villager == "Player" || villager == "Spouse")
                {
                    villager = villager != "Player" && villager != "Spouse" && villagers[villager + "VanillaName"] != "" ? villagers[villager + "VanillaName"] : villager;
                    name = (tokens[0] == "Ram" || tokens[0] == "Robin") ? tokens[0] : prename + villager;
                }
                if (villager == "Wizard")
                {
                    if (villagers["Razolyn" + "Sprite"] == "Yes" && (type == "S" || type == "SP"))
                        villager = "Razolyn";
                    if (villagers["Razolyn" + "Portrait"] == "Yes" && (type == "P" || type == "PP"))
                        villager = "Razolyn";
                }
            }
            if (type == "PHD")
                if (villager != "Mariner" && villager != "Welwick" && villager != "Witch" && villager != "" && villagers.ContainsKey(villager + "VanillaName"))
                {
                    if (villagers[villager + "Portrait"] == "HighRes" || villagers[villager + "Portrait"] == "HD")
                        output = "true";
                    if (villagers[villager + "Portrait"].Contains("HighRes") && villagers[villager + "Portrait"].Length > 7)
                        output = "true";
                    if (villagers[villager + "Portrait"].Contains("HD") && villagers[villager + "Portrait"].Length > 2)
                        output = "true";
                    if (!villagers[villager + "Portrait"].Contains("HD") && !villagers[villager + "Portrait"].Contains("HighRes"))
                        output = "false";
                }
            if (type == "SC")
                if (villager != "Mariner" && villager != "Welwick" && villager != "Witch" && villager != "" && villagers.ContainsKey(villager + "VanillaName"))
                {
                    if (villagers[villager + "Portrait"] == "HighRes" || villagers[villager + "Portrait"] == "HD")
                        output = "4";
                    if (villagers[villager + "Portrait"].Contains("HighRes") && villagers[villager + "Portrait"].Length > 7)
                        output = "4";
                    if (villagers[villager + "Portrait"].Contains("HD") && villagers[villager + "Portrait"].Length > 2)
                        output = "4";
                    if (!villagers[villager + "Portrait"].Contains("HD") && !villagers[villager + "Portrait"].Contains("HighRes"))
                        output = "1";
                }
            if ((type == "Gender" || type == "Firstname" || type == "Longname" || (type == "Name" && villager != "Razolyn" && villager != "Witch" && villager != "Worms") || (type == "Nickname" || type == "Profession")) && villager != "")
            {
                output = Names(villager, type);
                if (numTrim > 0 && output != "")
                {
                    numTrim = (output.Length <= numTrim) ? 1 : numTrim;
                    output = output[..numTrim];
                }
                else if (numTrim < 0 && output != "")
                {
                    numTrim = (output.Length <= -numTrim) ? 1 : -numTrim;
                    output = output[^numTrim..];
                }
            }
            else if ((villager != "Mariner" && villager != "Welwick" && villager != "Witch" && villager != "" && (type == "P" || type == "PP" || type == "PV")) || (villager != "" && (type == "S" || type == "SP" || type == "SV")))
            {
                output = (type == "P" || type == "PP" || type == "S" || type == "SP") ? Character(villager, modstat, smod, type2, mod2) : (type == "PV" || type == "SV") ? Version(villager, type) : output;
                if (type == "PP" || type == "SP")
                {
                    if (mod == "SVE")
                    {
                        name = (villager == "Wizard" || villager == "Razolyn") ? "Magnus" : name;
                        otherfolder = (otherfolder != "") ? otherfolder : name;
                        villager = villager == "Wizard" ? "Magnus" : villager;
                        prefix = (villager == "Dusty") ? (type == "SP") ? "" : otherfolder + div : otherfolder + div;
                    }
                    output = (villager != "Razolyn") ? villager + postvillager + output : villager + postvillager;
                    if (mod == "RR" && (villager == "Robin" || villager == "Ram"))
                        output = (villagers[villager + "Portrait"] == "Vanilla" && type == "PP") || (villagers[villager + "Sprite"] == "Vanilla" && type == "SP") ? name : output;
                    output = prefix + output + sufix;
                }
            }
            if (villagers.ContainsKey(villager + "VanillaName") && type == "HDM")
                if (villager != "Mariner" && villager != "Welwick" && villager != "Witch" && villager != "" && (villagers[villager + "Portrait"].Contains("HD")) || villagers[villager + "Portrait"].Contains("HighRes"))
                {
                    hdmod = helper.ModRegistry.IsLoaded("Arborsm.ScaleUpUnofficial") ? "ScUp" : "";
                    output = hdmod;
                }
            if (type == "AS" && villager != "Apples" && lang == "en")
                output = villager + "'s";
            if (type == "AS" && villager == "Apples" && lang == "en")
                output = villager[..^1] + "'s";
            output = (type3 == "L") ? output.ToLower() :
             (type3 == "U") ? output.ToUpper() : output;
            if (villager == "" && !pl && !sp)
            {
                foreach (string i in villagersnames)
                    if (input.Contains(i))
                    {
                        WriteText("Errors.json", "Bad format on Token: {{" + tokenerror + ":" + input + "}}", true);
                        pt = true;
                        break;
                    }
                if (!pt)
                    WriteText("Errors.json", "No Villager on Token: {{" + tokenerror + ":" + input + "}}", true);
            }
            if (vmods != "")
                output += vmods;
            return output;
        }
        public string[] Variables(string villager, string type)
        {
            string villager2 = "";
            string villager3 = "";
            string[] ret = Array.Empty<string>();
            string[] ret2 = Array.Empty<string>();
            string[] retf = Array.Empty<string>();
            string[] retm = Array.Empty<string>();
            string[] retr = Array.Empty<string>();
            if (villager == "Gil")
                villager2 = villager + "Sprite";
            if (villager == "Gunther")
                villager2 = villager + "Silvian";
            if (villager == "Leo")
                villager2 = "ParrotBoy";
            if (villager == "Marlon")
                villager2 = villager + "Fay";
            if (villager == "Morris")
                villager2 = villager + "Tod";
            if (villager == "Snail")
                villager2 = "SafariGuy";
            if (villager == "Wizard")
            {
                villager2 = "Magnus";
                villager3 = "Razolyn";
            }
            if (villager2 != "")
            {
                for (int i = 0; i < characterfiles.Length; i++)
                    characterfiles[i] = characterfiles[i].Replace(villager2, villager);
                for (int i = 0; i < portraitfiles.Length; i++)
                    portraitfiles[i] = portraitfiles[i].Replace(villager2, villager);
            }
            if (villager3 != "")
            {
                for (int i = 0; i < characterfiles.Length; i++)
                    characterfiles[i] = characterfiles[i].Replace(villager3, villager);
                for (int i = 0; i < portraitfiles.Length; i++)
                    portraitfiles[i] = portraitfiles[i].Replace(villager3, villager);
            }
            if (type == "Sprite")
                ret = Array.FindAll(characterfiles, e => e.Contains(villager, StringComparison.CurrentCulture)).ToArray();
            if (type == "Portrait")
                ret = Array.FindAll(portraitfiles, e => e.Contains(villager, StringComparison.CurrentCulture)).ToArray();
            List<string> list = new();
            List<string> listf = new();
            List<string> listm = new();
            for (int i = 0; i < ret.Length; i++)
            {
                if (ret[i][^3..] == "SVE" || ret[i][^3..] == "RAM")
                    ret[i] = ret[i][..^3];
                if (ret[i].Contains(genderchoices[0], StringComparison.CurrentCulture) && ret[i].Length > villager.Length + genderchoices[0].Length)
                    listf.Add(ret[i][(villager.Length + genderchoices[0].Length)..]);
                if (ret[i].Contains(genderchoices[1], StringComparison.CurrentCulture) && ret[i].Length > villager.Length + genderchoices[1].Length)
                    listm.Add(ret[i][(villager.Length + genderchoices[1].Length)..]);
                if (ret[i].Contains("Worms") && villagers[villager + type] == ret[i][(villager.Length)..])
                    list.Add("* " + ret[i][(villager.Length)..]);
                if (ret[i].Contains("Worms") && villagers[villager + type] != ret[i][(villager.Length)..])
                    list.Add(ret[i][(villager.Length)..]);
            }
            listf.Sort();
            listm.Sort();
            if (listm.Count == 0)
                for (int i = 0; i < listf.Count; i++)
                {
                    if (villagers[villager + type] == listf[i])
                        list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                    else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                        list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                    else
                        list.Add(listf[i] + " (" + genderchoices[0] + ")");
                }
            if (listf.Count == 0)
                for (int i = 0; i < listm.Count; i++)
                {
                    if (villagers[villager + type] == listm[i])
                        list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                    else if (villager2 != "" && villagers[villager2 + type] == listm[i])
                        list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                    else
                        list.Add(listm[i] + " (" + genderchoices[1] + ")");
                }
            if (listf.Count == listm.Count)
                for (int i = 0; i < listf.Count; i++)
                {
                    if (listm.Contains(listf[i]))
                    {
                        if (villagers[villager + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else
                            list.Add(listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                    }
                    if (!listm.Contains(listf[i]))
                    {
                        if (villagers[villager + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                        else
                            list.Add(listf[i] + " (" + genderchoices[0] + ")");
                    }
                    if (!listf.Contains(listm[i]))
                    {
                        if (villagers[villager + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                        else
                            list.Add(listm[i] + " (" + genderchoices[1] + ")");
                    }
                }
            if (listf.Count > listm.Count && listm.Count != 0)
                for (int i = 0; i < listf.Count; i++)
                {
                    if (listm.Contains(listf[i]))
                    {
                        if (villagers[villager + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else
                            list.Add(listf[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                    }
                    if (!listm.Contains(listf[i]))
                    {
                        if (villagers[villager + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                            list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                        else
                            list.Add(listf[i] + " (" + genderchoices[0] + ")");
                    }
                    if (listm.Count > i)
                        if (!listf.Contains(listm[i]))
                        {
                            if (villagers[villager + type] == listm[i])
                                list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                            else if (villager2 != "" && villagers[villager2 + type] == listm[i])
                                list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                            else
                                list.Add(listm[i] + " (" + genderchoices[1] + ")");
                        }
                }
            if (listf.Count < listm.Count && listf.Count != 0)
                for (int i = 0; i < listm.Count; i++)
                {
                    if (listf.Contains(listm[i]))
                    {
                        if (villagers[villager + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                        else
                            list.Add(listm[i] + " (" + genderchoices[0] + " & " + genderchoices[1] + ")");
                    }
                    if (!listf.Contains(listm[i]))
                    {
                        if (villagers[villager + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                        else if (villager2 != "" && villagers[villager2 + type] == listm[i])
                            list.Add("* " + listm[i] + " (" + genderchoices[1] + ")");
                        else
                            list.Add(listm[i] + " (" + genderchoices[1] + ")");
                    }
                    if (i < listf.Count)
                        if (!listm.Contains(listf[i]))
                        {
                            if (villagers[villager + type] == listf[i])
                                list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                            else if (villager2 != "" && villagers[villager2 + type] == listf[i])
                                list.Add("* " + listf[i] + " (" + genderchoices[0] + ")");
                            else
                                list.Add(listf[i] + " (" + genderchoices[0] + ")");
                        }
                }
            list.Sort();
            if (villagers[villager + type] == "Other" && villager != "Worms")
            {
                list.Add("* Other");
                list.Sort();
            }
            else if (villager != "Worms")
                list.Add("Other");
            if (villager != "Worms")
            {
                if (villagers[villager + type] == "Vanilla" && villagers[villager + "VanillaGender"] == "Female" && villagers[villager + "Vanilla" + type + "Gender"] == "Female")
                {
                    list.Add("* Vanilla (Female from this Mod)");
                    list.Sort();
                }
                else if (villagers[villager + type] == "Vanilla" && villagers[villager + "VanillaGender"] == "Female" && villagers[villager + "Vanilla" + type + "Gender"] == "Male")
                {
                    list.Add("* Vanilla (Male from this Mod)");
                    list.Sort();
                }
                else if (villagers[villager + type] == "Vanilla" && villagers[villager + "VanillaGender"] == "Male" && villagers[villager + "Vanilla" + type + "Gender"] == "Female")
                {
                    list.Add("* Vanilla (Female from this Mod)");
                    list.Sort();
                }
                else if (villagers[villager + type] == "Vanilla" && villagers[villager + "VanillaGender"] == "Male" && villagers[villager + "Vanilla" + type + "Gender"] == "Male")
                {
                    list.Add("* Vanilla (Male from this Mod)");
                    list.Sort();
                }
                else if (villagers[villager + type] == "Vanilla" && villagers[villager + "Vanilla" + type + "Gender"] == "FemaleMale")
                {
                    list.Add("* Vanilla (Female and Male from this Mod)");
                    list.Sort();
                }
                else if (villagers[villager + type] == "Vanilla" && villagers[villager + "Vanilla" + type + "Gender"] == "")
                {
                    list.Add("* Vanilla");
                    list.Sort();
                }
                else if (villagers[villager + "VanillaGender"] == "Female" && villagers[villager + "Vanilla" + type + "Gender"] == "Female")
                    list.Add("Vanilla (Female from this Mod)");
                else if (villagers[villager + "VanillaGender"] == "Female" && villagers[villager + "Vanilla" + type + "Gender"] == "Male")
                    list.Add("Vanilla (Male from this Mod)");
                else if (villagers[villager + "VanillaGender"] == "Male" && villagers[villager + "Vanilla" + type + "Gender"] == "Female")
                    list.Add("Vanilla (Female from this Mod)");
                else if (villagers[villager + "VanillaGender"] == "Male" && villagers[villager + "Vanilla" + type + "Gender"] == "Male")
                    list.Add("Vanilla (Male from this Mod)");
                else if (villagers[villager + "Vanilla" + type + "Gender"] == "FemaleMale")
                    list.Add("Vanilla (Female and Male from this Mod)");
                else if (villagers[villager + "Vanilla" + type + "Gender"] == "")
                    list.Add("Vanilla");
                }
                else if (villager == "Worms")
                {
                if (villagers[villager + type] == "Vanilla")
                {
                    list.Add("* Vanilla");
                    list.Sort();
                }
                else
                    list.Add("Vanilla");
                }

                    if (list.Count > 0)
                    {
                        list = list.Distinct().ToList();
                        for (int i = list.Count - 1; i >= 0; i--)
                        {
                            if (list[i].Contains("HighRes") && !helper.ModRegistry.IsLoaded("Arborsm.ScaleUpUnofficial"))
                                list.RemoveAt(i);
                            if (list[i].Contains("HD") && !helper.ModRegistry.IsLoaded("Arborsm.ScaleUpUnofficial"))
                                list.RemoveAt(i);
                        }
                        retr = list.ToArray();
                    }
                    return retr;
                }
        public string[] Genders(string villager)
        {
            string[] retc = Array.FindAll(characterfiles, e => e.Contains(villager, StringComparison.CurrentCulture)).ToArray();
            string[] retp = Array.FindAll(portraitfiles, e => e.Contains(villager, StringComparison.CurrentCulture)).ToArray();
            string[] ret = Array.Empty<string>();
            ret = ret.Concat(retc).ToArray();
            ret = ret.Concat(retp).ToArray();
            string[] retf = Array.FindAll(ret, e => e.Contains("Female", StringComparison.CurrentCulture)).ToArray();
            string[] retm = Array.FindAll(ret, e => e.Contains("Male", StringComparison.CurrentCulture)).ToArray();
            string[] retr = new string[2];
            if (retf.Length > 0 && retm.Length == 0 && villagers[villager + "VanillaGender"] == "Female")
            {
                retr[0] = villagers[villager + "Gender"] == "Female" ? "* Female" : "Female";
                retr[1] = villagers[villager + "Gender"] == "Female" ? "* Female" : "Female";
            }
            if (retf.Length > 0 && retm.Length == 0 && villagers[villager + "VanillaGender"] == "Male")
            {
                retr[0] = villagers[villager + "Gender"] == "Female" ? "* Female" : "Female";
                retr[1] = villagers[villager + "Gender"] == "Male" ? "* Male" : "Male";
            }
            if (retf.Length == 0 && retm.Length > 0 && villagers[villager + "VanillaGender"] == "Female")
            {
                retr[0] = villagers[villager + "Gender"] == "Female" ? "* Female" : "Female";
                retr[1] = villagers[villager + "Gender"] == "Male" ? "* Male" : "Male";
            }
            if (retf.Length == 0 && retm.Length > 0 && villagers[villager + "VanillaGender"] == "Male")
            {
                retr[0] = villagers[villager + "Gender"] == "Male" ? "* Male" : "Male";
                retr[1] = villagers[villager + "Gender"] == "Male" ? "* Male" : "Male";
            }
            if (retf.Length > 0 && retm.Length > 0)
            {
                retr[0] = villagers[villager + "Gender"] == "Female" ? "* Female" : "Female";
                retr[1] = villagers[villager + "Gender"] == "Male" ? "* Male" : "Male";
            }
            if (retf.Length == 0 && retm.Length == 0)
            {
                retr[0] = "* " + villagers[villager + "Gender"];
                retr[1] = "* " + villagers[villager + "Gender"];
            }
            Array.Sort(retr);
            return retr;
        }
        public static string Version(string villager, string type)
        {
            string version = "";
            if (type == "PV")
                version = villagers[villager + "Portrait"];
            if (type == "SV" && villager != "Worms")
                version = villagers[villager + "Sprite"];
            if (type == "SV" && villager == "Worms" && villagers[villager + "Sprite"] == "Chest")
                version = "CD";
            if (version == "Vanilla")
                version = "CD";
            return version;
        }
        public class Villager
        {
            public bool AllowsInput()
            {
                return true;
            }
            public bool CanHaveMultipleValues(string input = null)
            {
                if (input is null)
                    throw new ArgumentNullException(nameof(input));
                return false;
            }
            public bool UpdateContext()
            {
                return true;
            }
            public IEnumerable<string> GetValues(string input)
            {
                string output = "";
                string tokenerror = "Villager";
                if (input != null && Context.IsGameLaunched)
                    output = Villagers(input + "*V");
                if (input.IndexOf("placeholder") == -1)
                    WriteText("TestVillager.json", "{{" + tokenerror + ":" + input + "}} = " + output, false);
                yield return output;
            }
        }
        public class Word
        {
            public bool AllowsInput()
            {
                return true;
            }
            public bool CanHaveMultipleValues(string input = null)
            {
                if (input is null)
                    throw new ArgumentNullException(nameof(input));
                return false;
            }
            public bool UpdateContext()
            {
                return true;
            }
            public IEnumerable<string> GetValues(string input)
            {
                string output = "";
                string tokenerror = "Word";
                if (input != null && Context.IsGameLaunched)
                    output = Words(input + "*W");
                WriteText("TestWord.json", "{{" + tokenerror + ":" + input + "}} = " + output, false);
                yield return output;
            }
        }
        public static void WriteText(string namefile, string text, bool console)
        {
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            string filePath = helper.DirectoryPath + div + namefile;
            if (File.Exists(filePath))
            {
                string fileContent = File.ReadAllText(filePath);
                if (!fileContent.Contains(text))
                    File.AppendAllText(filePath, text + Environment.NewLine);
            }
            if (console)
                Console.Error.WriteLine(text);
        }
        public void GenerateWordsList()
        {
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            var lines = File.ReadAllLines(helper.DirectoryPath + div + "i18n" + div + "default.json");
            string ans = "";
            for (var i = 0; i < lines.Length; i += 1)
            {
                var line = lines[i];
                if (!line.Contains(@"/") && line[0].ToString() != @"{")
                {
                    string str = line;
                    Stack dels = new Stack();
                    for (int j = 0; j < str.Length; j++)
                    {
                        if (str[j] == '"' && j <= 2)
                        {
                            dels.Push(j);
                        }
                        else if (str[j] == '"' && dels.Count > 0)
                        {
                            int pos = (int)dels.Peek();
                            dels.Pop();
                            int len = j - 1 - pos;
                            ans = str.Substring(
                                pos + 1, len);
                        }
                        if (ans.Contains("Male") && !ans.Contains("Female"))
                        {
                            ans = ans[..^4];
                            words.Add(ans);
                        }
                    }
                }
                if (line.Contains('/'))
                {
                    break;
                }
            }
        }
        public void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            Dictionaries();
            PathsSearch();
            GenerateWordsList();
            playerGender = (Game1.player.IsMale) ? "Male" : "Female";
            playerName = Game1.player.Name;
            spouseGender = (Game1.player.spouse != null && villagers.ContainsKey(Game1.player.spouse + "Gender")) ? villagers[Game1.player.spouse + "Gender"] : "";
            spouseName = (Game1.player.spouse != null && villagers.ContainsKey(Game1.player.spouse + "Name")) ? villagers[Game1.player.spouse + "Name"] : "";
            string div = OperatingSystem.IsWindows() ? @"\" : @"/";
            for (int i = 0; i < writefiles.Count; i++)
            {
                string filePath = helper.DirectoryPath + div + writefiles[i] + ".json";
                if (File.Exists(filePath))
                    File.WriteAllText(filePath, string.Empty);
            }
            var apicp = helper.ModRegistry.GetApi<IContentPatcherAPI>("Pathoschild.ContentPatcher");
            var apigmcm = helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");

            villagers["RazolynSprite"] = (villagers["RazolynSprite"] == "Yes" || villagers["RazolynSprite"] == "yes" || villagers["RazolynSprite"] == "true" || villagers["RazolynSprite"] == "True") ? "Yes" : (villagers["RazolynSprite"] != "") ? "No" : "";
            if (villagers["RazolynSprite"] != "")
                villagers["RazolynSprite"] = (villagers["RazolynSprite"] == "Yes" && villagers["WizardGender"] == "Female" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "Yes" : (villagers["RazolynSprite"] == "Yes" && villagers["WizardGender"] == "Male" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "No" : "No";
            else if (villagers["RazolynSprite"] == "")
                villagers["RazolynSprite"] = (villagers["WizardGender"] == "Female" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "Yes" : "No";
            villagers["RazolynPortrait"] = (villagers["RazolynPortrait"] == "Yes" || villagers["RazolynPortrait"] == "yes" || villagers["RazolynPortrait"] == "true" || villagers["RazolynPortrait"] == "True") ? "Yes" : (villagers["RazolynPortrait"] != "") ? "No" : "";
            if (villagers["RazolynPortrait"] != "")
                villagers["RazolynPortrait"] = (villagers["RazolynPortrait"] == "Yes" && villagers["WizardGender"] == "Female" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "Yes" : (villagers["RazolynPortrait"] == "Yes" && villagers["WizardGender"] == "Male" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "No" : "No";
            else if (villagers["RazolynPortrait"] == "")
                villagers["RazolynPortrait"] = (villagers["WizardGender"] == "Female" && helper.ModRegistry.IsLoaded("misscoriel.razolyn") == true) ? "Yes" : "No";
            for (int i = 0; i < bachelorettes.Count; i++)
                bachelorettesGender = (villagers[bachelorettes[i] + "Gender"] == "Male") ? "Male" : bachelorettesGender;
            for (int i = 0; i < bachelors.Count; i++)
                bachelorsGender = (villagers[bachelors[i] + "Gender"] == "Male") ? "Male" : bachelorsGender;
            if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP") && bachelorettesGender == "Female")
                for (int i = 0; i < bachelorettesSVE.Count; i++)
                    bachelorettesGender = (villagers[bachelorettesSVE[i] + "Gender"] == "Male") ? "Male" : bachelorettesGender;
            if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP") && bachelorsGender == "Female")
                for (int i = 0; i < bachelorsSVE.Count; i++)
                    bachelorsGender = (villagers[bachelorsSVE[i] + "Gender"] == "Male") ? "Male" : bachelorsGender;
            if (!islangready && lang == "en" && Context.IsWorldReady)
                islangready = true;
            if (apigmcm != null && helper.ModRegistry.IsLoaded("spacechase0.GenericModConfigMenu"))
            {
                lang = LocalizedContentManager.CurrentLanguageCode.ToString();
                lang = (lang == "" || lang == "de" || lang == "en" || lang == "es" || lang == "fr" || lang == "hu" || lang == "it" || lang == "ja" || lang == "ko" || lang == "pt" || lang == "ru" || lang == "tr" || lang == "zh") ? lang : "en";
                apigmcm.Register(mod: this.ModManifest, reset: () => Config = new ModConfig(), save: () => this.Helper.WriteConfig(Config));
                if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                    apigmcm.AddPageLink(mod: this.ModManifest, pageId: "SVE", text: () => FixConf("ChangeSVEConf"), tooltip: () => FixConf("AccessSVEConf"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
                    apigmcm.AddPageLink(mod: this.ModManifest, pageId: "RAZ", text: () => FixConf("ChangeRAZConf"), tooltip: () => FixConf("AccessSVEConf"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
                    apigmcm.AddPageLink(mod: this.ModManifest, pageId: "RAM", text: () => FixConf("ChangeRAMConf"), tooltip: () => FixConf("AccessRAMConf"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (helper.ModRegistry.IsLoaded("Rafseazz.RSVCP") && false)
                    apigmcm.AddPageLink(mod: this.ModManifest, pageId: "RSV", text: () => FixConf("ChangeRSVConf"), tooltip: () => FixConf("AccessRSVConf"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Abigail")[0] != Genders("Abigail")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AbigailFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AbigailFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AbigailGender, setValue: val => Config.AbigailGender = FixName(val, "Abigail", "Gender"), allowedValues: Genders("Abigail"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AbigailFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AbigailFemaleName" + lang], getValue: () => Config.AbigailName, setValue: val => Config.AbigailName = FixName(val, "Abigail", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNickname") + FixConf("PreOf") + languagenames["AbigailFemaleName" + lang] + FixConf("PostNickname"), tooltip: () => FixConf("ChangeNickname") + FixConf("Of") + languagenames["AbigailFemaleName" + lang], getValue: () => Config.AbigailNickname, setValue: val => Config.AbigailNickname = FixName(val, "Abigail", "Nickname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AbigailFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AbigailFemaleName" + lang], getValue: () => Config.AbigailPortrait, setValue: val => Config.AbigailPortrait = FixName(val, "Abigail", "Portrait"), allowedValues: Variables("Abigail", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AbigailFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AbigailFemaleName" + lang], getValue: () => Config.AbigailSprite, setValue: val => Config.AbigailSprite = FixName(val, "Abigail", "Sprite"), allowedValues: Variables("Abigail", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Alex")[0] != Genders("Alex")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AlexMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AlexMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AlexGender, setValue: val => Config.AlexGender = FixName(val, "Alex", "Gender"), allowedValues: Genders("Alex"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AlexMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AlexMaleName" + lang], getValue: () => Config.AlexName, setValue: val => Config.AlexName = FixName(val, "Alex", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AlexMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AlexMaleName" + lang], getValue: () => Config.AlexPortrait, setValue: val => Config.AlexPortrait = FixName(val, "Alex", "Portrait"), allowedValues: Variables("Alex", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AlexMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AlexMaleName" + lang], getValue: () => Config.AlexSprite, setValue: val => Config.AlexSprite = FixName(val, "Alex", "Sprite"), allowedValues: Variables("Alex", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Bear")[0] != Genders("Bear")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + languagenames["BearMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + languagenames["BearMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BearGender, setValue: val => Config.BearGender = FixName(val, "Bear", "Gender"), allowedValues: Genders("Bear"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + languagenames["BearMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromM") + languagenames["BearMaleName" + lang], getValue: () => Config.BearName, setValue: val => Config.BearName = FixName(val, "Bear", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + languagenames["BearMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromM") + languagenames["BearMaleName" + lang], getValue: () => Config.BearPortrait, setValue: val => Config.BearPortrait = FixName(val, "Bear", "Portrait"), allowedValues: Variables("Bear", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + languagenames["BearMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + languagenames["BearMaleName" + lang], getValue: () => Config.BearSprite, setValue: val => Config.BearSprite = FixName(val, "Bear", "Sprite"), allowedValues: Variables("Bear", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Birdie")[0] != Genders("Birdie")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BirdieFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BirdieFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BirdieGender, setValue: val => Config.BirdieGender = FixName(val, "Birdie", "Gender"), allowedValues: Genders("Birdie"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BirdieFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BirdieFemaleName" + lang], getValue: () => Config.BirdieName, setValue: val => Config.BirdieName = FixName(val, "Birdie", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BirdieFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BirdieFemaleName" + lang], getValue: () => Config.BirdiePortrait, setValue: val => Config.BirdiePortrait = FixName(val, "Birdie", "Portrait"), allowedValues: Variables("Birdie", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BirdieFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BirdieFemaleName" + lang], getValue: () => Config.BirdieSprite, setValue: val => Config.BirdieSprite = FixName(val, "Birdie", "Sprite"), allowedValues: Variables("Birdie", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Bouncer")[0] != Genders("Bouncer")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + languagenames["BouncerMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + languagenames["BouncerMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BouncerGender, setValue: val => Config.BouncerGender = FixName(val, "Bouncer", "Gender"), allowedValues: Genders("Bouncer"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + languagenames["BouncerMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromM") + languagenames["BouncerMaleName" + lang], getValue: () => Config.BouncerName, setValue: val => Config.BouncerName = FixName(val, "Bouncer", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + languagenames["BouncerMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromM") + languagenames["BouncerMaleName" + lang], getValue: () => Config.BouncerPortrait, setValue: val => Config.BouncerPortrait = FixName(val, "Bouncer", "Portrait"), allowedValues: Variables("Bouncer", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + languagenames["BouncerMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + languagenames["BouncerMaleName" + lang], getValue: () => Config.BouncerSprite, setValue: val => Config.BouncerSprite = FixName(val, "Bouncer", "Sprite"), allowedValues: Variables("Bouncer", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Caroline")[0] != Genders("Caroline")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["CarolineFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["CarolineFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.CarolineGender, setValue: val => Config.CarolineGender = FixName(val, "Caroline", "Gender"), allowedValues: Genders("Caroline"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["CarolineFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["CarolineFemaleName" + lang], getValue: () => Config.CarolineName, setValue: val => Config.CarolineName = FixName(val, "Caroline", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["CarolineFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["CarolineFemaleName" + lang], getValue: () => Config.CarolinePortrait, setValue: val => Config.CarolinePortrait = FixName(val, "Caroline", "Portrait"), allowedValues: Variables("Caroline", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["CarolineFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["CarolineFemaleName" + lang], getValue: () => Config.CarolineSprite, setValue: val => Config.CarolineSprite = FixName(val, "Caroline", "Sprite"), allowedValues: Variables("Caroline", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Clint")[0] != Genders("Clint")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ClintMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ClintMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ClintGender, setValue: val => Config.ClintGender = FixName(val, "Clint", "Gender"), allowedValues: Genders("Clint"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ClintMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ClintMaleName" + lang], getValue: () => Config.ClintName, setValue: val => Config.ClintName = FixName(val, "Clint", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ClintMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ClintMaleName" + lang], getValue: () => Config.ClintPortrait, setValue: val => Config.ClintPortrait = FixName(val, "Clint", "Portrait"), allowedValues: Variables("Clint", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ClintMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ClintMaleName" + lang], getValue: () => Config.ClintSprite, setValue: val => Config.ClintSprite = FixName(val, "Clint", "Sprite"), allowedValues: Variables("Clint", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Demetrius")[0] != Genders("Demetrius")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["DemetriusMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["DemetriusMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.DemetriusGender, setValue: val => Config.DemetriusGender = FixName(val, "Demetrius", "Gender"), allowedValues: Genders("Demetrius"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["DemetriusMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["DemetriusMaleName" + lang], getValue: () => Config.DemetriusName, setValue: val => Config.DemetriusName = FixName(val, "Demetrius", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["DemetriusMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["DemetriusMaleName" + lang], getValue: () => Config.DemetriusPortrait, setValue: val => Config.DemetriusPortrait = FixName(val, "Demetrius", "Portrait"), allowedValues: Variables("Demetrius", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["DemetriusMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["DemetriusMaleName" + lang], getValue: () => Config.DemetriusSprite, setValue: val => Config.DemetriusSprite = FixName(val, "Demetrius", "Sprite"), allowedValues: Variables("Demetrius", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Dwarf")[0] != Genders("Dwarf")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + languagenames["DwarfMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + languagenames["DwarfMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.DwarfGender, setValue: val => Config.DwarfGender = FixName(val, "Dwarf", "Gender"), allowedValues: Genders("Dwarf"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + languagenames["DwarfMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromM") + languagenames["DwarfMaleName" + lang], getValue: () => Config.DwarfName, setValue: val => Config.DwarfName = FixName(val, "Dwarf", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + languagenames["DwarfMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromM") + languagenames["DwarfMaleName" + lang], getValue: () => Config.DwarfPortrait, setValue: val => Config.DwarfPortrait = FixName(val, "Dwarf", "Portrait"), allowedValues: Variables("Dwarf", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + languagenames["DwarfMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + languagenames["DwarfMaleName" + lang], getValue: () => Config.DwarfSprite, setValue: val => Config.DwarfSprite = FixName(val, "Dwarf", "Sprite"), allowedValues: Variables("Dwarf", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Elliott")[0] != Genders("Elliott")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ElliottMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ElliottMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ElliottGender, setValue: val => Config.ElliottGender = FixName(val, "Elliott", "Gender"), allowedValues: Genders("Elliott"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ElliottMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ElliottMaleName" + lang], getValue: () => Config.ElliottName, setValue: val => Config.ElliottName = FixName(val, "Elliott", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ElliottMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ElliottMaleName" + lang], getValue: () => Config.ElliottPortrait, setValue: val => Config.ElliottPortrait = FixName(val, "Elliott", "Portrait"), allowedValues: Variables("Elliott", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ElliottMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ElliottMaleName" + lang], getValue: () => Config.ElliottSprite, setValue: val => Config.ElliottSprite = FixName(val, "Elliott", "Sprite"), allowedValues: Variables("Elliott", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Emily")[0] != Genders("Emily")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["EmilyFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["EmilyFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.EmilyGender, setValue: val => Config.EmilyGender = FixName(val, "Emily", "Gender"), allowedValues: Genders("Emily"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["EmilyFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["EmilyFemaleName" + lang], getValue: () => Config.EmilyName, setValue: val => Config.EmilyName = FixName(val, "Emily", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["EmilyFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["EmilyFemaleName" + lang], getValue: () => Config.EmilyPortrait, setValue: val => Config.EmilyPortrait = FixName(val, "Emily", "Portrait"), allowedValues: Variables("Emily", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["EmilyFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["EmilyFemaleName" + lang], getValue: () => Config.EmilySprite, setValue: val => Config.EmilySprite = FixName(val, "Emily", "Sprite"), allowedValues: Variables("Emily", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Evelyn")[0] != Genders("Evelyn")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["EvelynFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["EvelynFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.EvelynGender, setValue: val => Config.EvelynGender = FixName(val, "Evelyn", "Gender"), allowedValues: Genders("Evelyn"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["EvelynFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["EvelynFemaleName" + lang], getValue: () => Config.EvelynName, setValue: val => Config.EvelynName = FixName(val, "Evelyn", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["EvelynFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["EvelynFemaleName" + lang], getValue: () => Config.EvelynPortrait, setValue: val => Config.EvelynPortrait = FixName(val, "Evelyn", "Portrait"), allowedValues: Variables("Evelyn", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["EvelynFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["EvelynFemaleName" + lang], getValue: () => Config.EvelynSprite, setValue: val => Config.EvelynSprite = FixName(val, "Evelyn", "Sprite"), allowedValues: Variables("Evelyn", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Fizz")[0] != Genders("Fizz")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["FizzMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["FizzMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.FizzGender, setValue: val => Config.FizzGender = FixName(val, "Fizz", "Gender"), allowedValues: Genders("Fizz"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["FizzMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["FizzMaleName" + lang], getValue: () => Config.FizzName, setValue: val => Config.FizzName = FixName(val, "Fizz", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["FizzMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["FizzMaleName" + lang], getValue: () => Config.FizzPortrait, setValue: val => Config.FizzPortrait = FixName(val, "Fizz", "Portrait"), allowedValues: Variables("Fizz", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["FizzMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["FizzMaleName" + lang], getValue: () => Config.FizzSprite, setValue: val => Config.FizzSprite = FixName(val, "Fizz", "Sprite"), allowedValues: Variables("Fizz", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("George")[0] != Genders("George")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["GeorgeMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["GeorgeMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.GeorgeGender, setValue: val => Config.GeorgeGender = FixName(val, "George", "Gender"), allowedValues: Genders("George"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["GeorgeMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["GeorgeMaleName" + lang], getValue: () => Config.GeorgeName, setValue: val => Config.GeorgeName = FixName(val, "George", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["GeorgeMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["GeorgeMaleName" + lang], getValue: () => Config.GeorgePortrait, setValue: val => Config.GeorgePortrait = FixName(val, "George", "Portrait"), allowedValues: Variables("George", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["GeorgeMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["GeorgeMaleName" + lang], getValue: () => Config.GeorgeSprite, setValue: val => Config.GeorgeSprite = FixName(val, "George", "Sprite"), allowedValues: Variables("George", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Gil")[0] != Genders("Gil")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["GilMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["GilMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.GilGender, setValue: val => Config.GilGender = FixName(val, "Gil", "Gender"), allowedValues: Genders("Gil"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["GilMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["GilMaleName" + lang], getValue: () => Config.GilName, setValue: val => Config.GilName = FixName(val, "Gil", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["GilMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["GilMaleName" + lang], getValue: () => Config.GilPortrait, setValue: val => Config.GilPortrait = FixName(val, "Gil", "Portrait"), allowedValues: Variables("Gil", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["GilMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["GilMaleName" + lang], getValue: () => Config.GilSprite, setValue: val => Config.GilSprite = FixName(val, "Gil", "Sprite"), allowedValues: Variables("Gil", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Governor")[0] != Genders("Governor")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + FixConf("Governor" + villagers["GovernorGender"]) + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + FixConf("Governor" + villagers["GovernorGender"]) + FixConf("ChangeGender"), getValue: () => Config.GovernorGender, setValue: val => Config.GovernorGender = FixName(val, "Governor", "Gender"), allowedValues: Genders("Governor"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + FixConf("Governor" + villagers["GovernorGender"]) + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromM") + FixConf("Governor" + villagers["GovernorGender"]), getValue: () => Config.GovernorPortrait, setValue: val => Config.GovernorPortrait = FixName(val, "Governor", "Portrait"), allowedValues: Variables("Governor", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + FixConf("Governor" + villagers["GovernorGender"]) + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + FixConf("Governor" + villagers["GovernorGender"]), getValue: () => Config.GovernorSprite, setValue: val => Config.GovernorSprite = FixName(val, "Governor", "Sprite"), allowedValues: Variables("Governor", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Grandpa")[0] != Genders("Grandpa")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromMr") + FixConf("GrandpaMale") + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheMr") + FixConf("GrandpaMale") + FixConf("ChangeGender"), getValue: () => Config.GrandpaGender, setValue: val => Config.GrandpaGender = FixName(val, "Grandpa", "Gender"), allowedValues: Genders("Grandpa"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromMr") + FixConf("GrandpaMale") + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromMr") + FixConf("GrandpaMale"), getValue: () => Config.GrandpaPortrait, setValue: val => Config.GrandpaPortrait = FixName(val, "Grandpa", "Portrait"), allowedValues: Variables("Grandpa", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromMr") + FixConf("GrandpaMale") + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromMr") + FixConf("GrandpaMale"), getValue: () => Config.GrandpaSprite, setValue: val => Config.GrandpaSprite = FixName(val, "Grandpa", "Sprite"), allowedValues: Variables("Grandpa", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Gunther")[0] != Genders("Gunther")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["GuntherMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["GuntherMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.GuntherGender, setValue: val => Config.GuntherGender = FixName(val, "Gunther", "Gender"), allowedValues: Genders("Gunther"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["GuntherMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["GuntherMaleName" + lang], getValue: () => Config.GuntherName, setValue: val => Config.GuntherName = FixName(val, "Gunther", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["GuntherMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["GuntherMaleName" + lang], getValue: () => Config.GuntherPortrait, setValue: val => Config.GuntherPortrait = FixName(val, "Gunther", "Portrait"), allowedValues: Variables("Gunther", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["GuntherMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["GuntherMaleName" + lang], getValue: () => Config.GuntherSprite, setValue: val => Config.GuntherSprite = FixName(val, "Gunther", "Sprite"), allowedValues: Variables("Gunther", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Gus")[0] != Genders("Gus")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["GusMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["GusMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.GusGender, setValue: val => Config.GusGender = FixName(val, "Gus", "Gender"), allowedValues: Genders("Gus"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["GusMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["GusMaleName" + lang], getValue: () => Config.GusName, setValue: val => Config.GusName = FixName(val, "Gus", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["GusMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["GusMaleName" + lang], getValue: () => Config.GusPortrait, setValue: val => Config.GusPortrait = FixName(val, "Gus", "Portrait"), allowedValues: Variables("Gus", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["GusMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["GusMaleName" + lang], getValue: () => Config.GusSprite, setValue: val => Config.GusSprite = FixName(val, "Gus", "Sprite"), allowedValues: Variables("Gus", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Haley")[0] != Genders("Haley")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["HaleyFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["HaleyFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.HaleyGender, setValue: val => Config.HaleyGender = FixName(val, "Haley", "Gender"), allowedValues: Genders("Haley"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["HaleyFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["HaleyFemaleName" + lang], getValue: () => Config.HaleyName, setValue: val => Config.HaleyName = FixName(val, "Haley", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["HaleyFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["HaleyFemaleName" + lang], getValue: () => Config.HaleyPortrait, setValue: val => Config.HaleyPortrait = FixName(val, "Haley", "Portrait"), allowedValues: Variables("Haley", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["HaleyFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["HaleyFemaleName" + lang], getValue: () => Config.HaleySprite, setValue: val => Config.HaleySprite = FixName(val, "Haley", "Sprite"), allowedValues: Variables("Haley", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Harvey")[0] != Genders("Harvey")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["HarveyMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["HarveyMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.HarveyGender, setValue: val => Config.HarveyGender = FixName(val, "Harvey", "Gender"), allowedValues: Genders("Harvey"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["HarveyMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["HarveyMaleName" + lang], getValue: () => Config.HarveyName, setValue: val => Config.HarveyName = FixName(val, "Harvey", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["HarveyMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["HarveyMaleName" + lang], getValue: () => Config.HarveyPortrait, setValue: val => Config.HarveyPortrait = FixName(val, "Harvey", "Portrait"), allowedValues: Variables("Harvey", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["HarveyMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["HarveyMaleName" + lang], getValue: () => Config.HarveySprite, setValue: val => Config.HarveySprite = FixName(val, "Harvey", "Sprite"), allowedValues: Variables("Harvey", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Henchman")[0] != Genders("Henchman")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + languagenames["HenchmanMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + languagenames["HenchmanMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.HenchmanGender, setValue: val => Config.HenchmanGender = FixName(val, "Henchman", "Gender"), allowedValues: Genders("Henchman"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + languagenames["HenchmanMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromM") + languagenames["HenchmanMaleName" + lang], getValue: () => Config.HenchmanName, setValue: val => Config.HenchmanName = FixName(val, "Henchman", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + languagenames["HenchmanMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromM") + languagenames["HenchmanMaleName" + lang], getValue: () => Config.HenchmanPortrait, setValue: val => Config.HenchmanPortrait = FixName(val, "Henchman", "Portrait"), allowedValues: Variables("Henchman", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + languagenames["HenchmanMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + languagenames["HenchmanMaleName" + lang], getValue: () => Config.HenchmanSprite, setValue: val => Config.HenchmanSprite = FixName(val, "Henchman", "Sprite"), allowedValues: Variables("Henchman", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Jas")[0] != Genders("Jas")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JasFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JasFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JasGender, setValue: val => Config.JasGender = FixName(val, "Jas", "Gender"), allowedValues: Genders("Jas"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JasFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JasFemaleName" + lang], getValue: () => Config.JasName, setValue: val => Config.JasName = FixName(val, "Jas", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JasFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JasFemaleName" + lang], getValue: () => Config.JasPortrait, setValue: val => Config.JasPortrait = FixName(val, "Jas", "Portrait"), allowedValues: Variables("Jas", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JasFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JasFemaleName" + lang], getValue: () => Config.JasSprite, setValue: val => Config.JasSprite = FixName(val, "Jas", "Sprite"), allowedValues: Variables("Jas", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Jodi")[0] != Genders("Jodi")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JodiFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JodiFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JodiGender, setValue: val => Config.JodiGender = FixName(val, "Jodi", "Gender"), allowedValues: Genders("Jodi"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JodiFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JodiFemaleName" + lang], getValue: () => Config.JodiName, setValue: val => Config.JodiName = FixName(val, "Jodi", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JodiFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JodiFemaleName" + lang], getValue: () => Config.JodiPortrait, setValue: val => Config.JodiPortrait = FixName(val, "Jodi", "Portrait"), allowedValues: Variables("Jodi", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JodiFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JodiFemaleName" + lang], getValue: () => Config.JodiSprite, setValue: val => Config.JodiSprite = FixName(val, "Jodi", "Sprite"), allowedValues: Variables("Jodi", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Kent")[0] != Genders("Kent")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KentMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KentMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KentGender, setValue: val => Config.KentGender = FixName(val, "Kent", "Gender"), allowedValues: Genders("Kent"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KentMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KentMaleName" + lang], getValue: () => Config.KentName, setValue: val => Config.KentName = FixName(val, "Kent", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KentMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KentMaleName" + lang], getValue: () => Config.KentPortrait, setValue: val => Config.KentPortrait = FixName(val, "Kent", "Portrait"), allowedValues: Variables("Kent", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KentMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KentMaleName" + lang], getValue: () => Config.KentSprite, setValue: val => Config.KentSprite = FixName(val, "Kent", "Sprite"), allowedValues: Variables("Kent", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Krobus")[0] != Genders("Krobus")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KrobusMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KrobusMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KrobusGender, setValue: val => Config.KrobusGender = FixName(val, "Krobus", "Gender"), allowedValues: Genders("Krobus"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KrobusMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KrobusMaleName" + lang], getValue: () => Config.KrobusName, setValue: val => Config.KrobusName = FixName(val, "Krobus", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KrobusMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KrobusMaleName" + lang], getValue: () => Config.KrobusPortrait, setValue: val => Config.KrobusPortrait = FixName(val, "Krobus", "Portrait"), allowedValues: Variables("Krobus", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KrobusMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KrobusMaleName" + lang], getValue: () => Config.KrobusSprite, setValue: val => Config.KrobusSprite = FixName(val, "Krobus", "Sprite"), allowedValues: Variables("Krobus", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Leah")[0] != Genders("Leah")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LeahFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LeahFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LeahGender, setValue: val => Config.LeahGender = FixName(val, "Leah", "Gender"), allowedValues: Genders("Leah"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LeahFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LeahFemaleName" + lang], getValue: () => Config.LeahName, setValue: val => Config.LeahName = FixName(val, "Leah", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LeahFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LeahFemaleName" + lang], getValue: () => Config.LeahPortrait, setValue: val => Config.LeahPortrait = FixName(val, "Leah", "Portrait"), allowedValues: Variables("Leah", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LeahFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LeahFemaleName" + lang], getValue: () => Config.LeahSprite, setValue: val => Config.LeahSprite = FixName(val, "Leah", "Sprite"), allowedValues: Variables("Leah", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Leo")[0] != Genders("Leo")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LeoMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LeoMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LeoGender, setValue: val => Config.LeoGender = FixName(val, "Leo", "Gender"), allowedValues: Genders("Leo"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LeoMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LeoMaleName" + lang], getValue: () => Config.LeoName, setValue: val => Config.LeoName = FixName(val, "Leo", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LeoMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LeoMaleName" + lang], getValue: () => Config.LeoPortrait, setValue: val => Config.LeoPortrait = FixName(val, "Leo", "Portrait"), allowedValues: Variables("Leo", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LeoMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LeoMaleName" + lang], getValue: () => Config.LeoSprite, setValue: val => Config.LeoSprite = FixName(val, "Leo", "Sprite"), allowedValues: Variables("Leo", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Lewis")[0] != Genders("Lewis")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LewisMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LewisMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LewisGender, setValue: val => Config.LewisGender = FixName(val, "Lewis", "Gender"), allowedValues: Genders("Lewis"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LewisMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LewisMaleName" + lang], getValue: () => Config.LewisName, setValue: val => Config.LewisName = FixName(val, "Lewis", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LewisMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LewisMaleName" + lang], getValue: () => Config.LewisPortrait, setValue: val => Config.LewisPortrait = FixName(val, "Lewis", "Portrait"), allowedValues: Variables("Lewis", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LewisMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LewisMaleName" + lang], getValue: () => Config.LewisSprite, setValue: val => Config.LewisSprite = FixName(val, "Lewis", "Sprite"), allowedValues: Variables("Lewis", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Linus")[0] != Genders("Linus")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LinusMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LinusMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LinusGender, setValue: val => Config.LinusGender = FixName(val, "Linus", "Gender"), allowedValues: Genders("Linus"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LinusMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LinusMaleName" + lang], getValue: () => Config.LinusName, setValue: val => Config.LinusName = FixName(val, "Linus", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LinusMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LinusMaleName" + lang], getValue: () => Config.LinusPortrait, setValue: val => Config.LinusPortrait = FixName(val, "Linus", "Portrait"), allowedValues: Variables("Linus", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LinusMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LinusMaleName" + lang], getValue: () => Config.LinusSprite, setValue: val => Config.LinusSprite = FixName(val, "Linus", "Sprite"), allowedValues: Variables("Linus", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Mariner")[0] != Genders("Mariner")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + languagenames["MarinerMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheM") + languagenames["MarinerMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MarinerGender, setValue: val => Config.MarinerGender = FixName(val, "Mariner", "Gender"), allowedValues: Genders("Mariner"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + languagenames["MarinerMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromM") + languagenames["MarinerMaleName" + lang], getValue: () => Config.MarinerName, setValue: val => Config.MarinerName = FixName(val, "Mariner", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + languagenames["MarinerMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromM") + languagenames["MarinerMaleName" + lang], getValue: () => Config.MarinerSprite, setValue: val => Config.MarinerSprite = FixName(val, "Mariner", "Sprite"), allowedValues: Variables("Mariner", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Marlon")[0] != Genders("Marlon")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MarlonMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MarlonMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MarlonGender, setValue: val => Config.MarlonGender = FixName(val, "Marlon", "Gender"), allowedValues: Genders("Marlon"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MarlonMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MarlonMaleName" + lang], getValue: () => Config.MarlonName, setValue: val => Config.MarlonName = FixName(val, "Marlon", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MarlonMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MarlonMaleName" + lang], getValue: () => Config.MarlonPortrait, setValue: val => Config.MarlonPortrait = FixName(val, "Marlon", "Portrait"), allowedValues: Variables("Marlon", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MarlonMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MarlonMaleName" + lang], getValue: () => Config.MarlonSprite, setValue: val => Config.MarlonSprite = FixName(val, "Marlon", "Sprite"), allowedValues: Variables("Marlon", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Marnie")[0] != Genders("Marnie")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MarnieFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MarnieFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MarnieGender, setValue: val => Config.MarnieGender = FixName(val, "Marnie", "Gender"), allowedValues: Genders("Marnie"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MarnieFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MarnieFemaleName" + lang], getValue: () => Config.MarnieName, setValue: val => Config.MarnieName = FixName(val, "Marnie", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MarnieFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MarnieFemaleName" + lang], getValue: () => Config.MarniePortrait, setValue: val => Config.MarniePortrait = FixName(val, "Marnie", "Portrait"), allowedValues: Variables("Marnie", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MarnieFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MarnieFemaleName" + lang], getValue: () => Config.MarnieSprite, setValue: val => Config.MarnieSprite = FixName(val, "Marnie", "Sprite"), allowedValues: Variables("Marnie", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Maru")[0] != Genders("Maru")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MaruFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MaruFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MaruGender, setValue: val => Config.MaruGender = FixName(val, "Maru", "Gender"), allowedValues: Genders("Maru"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MaruFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MaruFemaleName" + lang], getValue: () => Config.MaruName, setValue: val => Config.MaruName = FixName(val, "Maru", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MaruFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MaruFemaleName" + lang], getValue: () => Config.MaruPortrait, setValue: val => Config.MaruPortrait = FixName(val, "Maru", "Portrait"), allowedValues: Variables("Maru", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MaruFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MaruFemaleName" + lang], getValue: () => Config.MaruSprite, setValue: val => Config.MaruSprite = FixName(val, "Maru", "Sprite"), allowedValues: Variables("Maru", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Morris")[0] != Genders("Morris")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MorrisMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MorrisMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MorrisGender, setValue: val => Config.MorrisGender = FixName(val, "Morris", "Gender"), allowedValues: Genders("Morris"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MorrisMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MorrisMaleName" + lang], getValue: () => Config.MorrisName, setValue: val => Config.MorrisName = FixName(val, "Morris", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MorrisMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MorrisMaleName" + lang], getValue: () => Config.MorrisPortrait, setValue: val => Config.MorrisPortrait = FixName(val, "Morris", "Portrait"), allowedValues: Variables("Morris", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MorrisMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MorrisMaleName" + lang], getValue: () => Config.MorrisSprite, setValue: val => Config.MorrisSprite = FixName(val, "Morris", "Sprite"), allowedValues: Variables("Morris", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("MrQi")[0] != Genders("MrQi")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromMr") + languagenames["MrQiMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheMr") + languagenames["MrQiMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MrQiGender, setValue: val => Config.MrQiGender = FixName(val, "MrQi", "Gender"), allowedValues: Genders("MrQi"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromMr") + languagenames["MrQiMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromMr") + languagenames["MrQiMaleName" + lang], getValue: () => Config.MrQiName, setValue: val => Config.MrQiName = FixName(val, "MrQi", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromMr") + languagenames["MrQiMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromMr") + languagenames["MrQiMaleName" + lang], getValue: () => Config.MrQiPortrait, setValue: val => Config.MrQiPortrait = FixName(val, "MrQi", "Portrait"), allowedValues: Variables("MrQi", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromMr") + languagenames["MrQiMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromMr") + languagenames["MrQiMaleName" + lang], getValue: () => Config.MrQiSprite, setValue: val => Config.MrQiSprite = FixName(val, "MrQi", "Sprite"), allowedValues: Variables("MrQi", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Pam")[0] != Genders("Pam")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PamFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PamFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PamGender, setValue: val => Config.PamGender = FixName(val, "Pam", "Gender"), allowedValues: Genders("Pam"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PamFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PamFemaleName" + lang], getValue: () => Config.PamName, setValue: val => Config.PamName = FixName(val, "Pam", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PamFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PamFemaleName" + lang], getValue: () => Config.PamPortrait, setValue: val => Config.PamPortrait = FixName(val, "Pam", "Portrait"), allowedValues: Variables("Pam", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PamFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PamFemaleName" + lang], getValue: () => Config.PamSprite, setValue: val => Config.PamSprite = FixName(val, "Pam", "Sprite"), allowedValues: Variables("Pam", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Penny")[0] != Genders("Penny")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PennyFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PennyFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PennyGender, setValue: val => Config.PennyGender = FixName(val, "Penny", "Gender"), allowedValues: Genders("Penny"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PennyFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PennyFemaleName" + lang], getValue: () => Config.PennyName, setValue: val => Config.PennyName = FixName(val, "Penny", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PennyFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PennyFemaleName" + lang], getValue: () => Config.PennyPortrait, setValue: val => Config.PennyPortrait = FixName(val, "Penny", "Portrait"), allowedValues: Variables("Penny", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PennyFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PennyFemaleName" + lang], getValue: () => Config.PennySprite, setValue: val => Config.PennySprite = FixName(val, "Penny", "Sprite"), allowedValues: Variables("Penny", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Pierre")[0] != Genders("Pierre")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PierreMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PierreMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PierreGender, setValue: val => Config.PierreGender = FixName(val, "Pierre", "Gender"), allowedValues: Genders("Pierre"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PierreMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PierreMaleName" + lang], getValue: () => Config.PierreName, setValue: val => Config.PierreName = FixName(val, "Pierre", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PierreMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PierreMaleName" + lang], getValue: () => Config.PierrePortrait, setValue: val => Config.PierrePortrait = FixName(val, "Pierre", "Portrait"), allowedValues: Variables("Pierre", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PierreMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PierreMaleName" + lang], getValue: () => Config.PierreSprite, setValue: val => Config.PierreSprite = FixName(val, "Pierre", "Sprite"), allowedValues: Variables("Pierre", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Robin")[0] != Genders("Robin")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["RobinFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["RobinFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.RobinGender, setValue: val => Config.RobinGender = FixName(val, "Robin", "Gender"), allowedValues: Genders("Robin"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["RobinFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["RobinFemaleName" + lang], getValue: () => Config.RobinName, setValue: val => Config.RobinName = FixName(val, "Robin", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["RobinFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["RobinFemaleName" + lang], getValue: () => Config.RobinPortrait, setValue: val => Config.RobinPortrait = FixName(val, "Robin", "Portrait"), allowedValues: Variables("Robin", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["RobinFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["RobinFemaleName" + lang], getValue: () => Config.RobinSprite, setValue: val => Config.RobinSprite = FixName(val, "Robin", "Sprite"), allowedValues: Variables("Robin", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Sam")[0] != Genders("Sam")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SamMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SamGender, setValue: val => Config.SamGender = FixName(val, "Sam", "Gender"), allowedValues: Genders("Sam"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreShortname") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostShortname"), tooltip: () => FixConf("ChangeShortname") + FixConf("Of") + languagenames["SamMaleName" + lang], getValue: () => Config.SamName, setValue: val => Config.SamName = FixName(val, "Sam", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNickname") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostNickname"), tooltip: () => FixConf("ChangeNickname") + FixConf("Of") + languagenames["SamMaleName" + lang], getValue: () => Config.SamNickname, setValue: val => Config.SamNickname = FixName(val, "Sam", "Nickname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreLongname") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostLongname"), tooltip: () => FixConf("ChangeLongname") + FixConf("Of") + languagenames["SamMaleName" + lang], getValue: () => Config.SamLongname, setValue: val => Config.SamLongname = FixName(val, "Sam", "Longname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SamMaleName" + lang], getValue: () => Config.SamPortrait, setValue: val => Config.SamPortrait = FixName(val, "Sam", "Portrait"), allowedValues: Variables("Sam", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SamMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SamMaleName" + lang], getValue: () => Config.SamSprite, setValue: val => Config.SamSprite = FixName(val, "Sam", "Sprite"), allowedValues: Variables("Sam", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Sandy")[0] != Genders("Sandy")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SandyFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SandyFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SandyGender, setValue: val => Config.SandyGender = FixName(val, "Sandy", "Gender"), allowedValues: Genders("Sandy"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SandyFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SandyFemaleName" + lang], getValue: () => Config.SandyName, setValue: val => Config.SandyName = FixName(val, "Sandy", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SandyFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SandyFemaleName" + lang], getValue: () => Config.SandyPortrait, setValue: val => Config.SandyPortrait = FixName(val, "Sandy", "Portrait"), allowedValues: Variables("Sandy", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SandyFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SandyFemaleName" + lang], getValue: () => Config.SandySprite, setValue: val => Config.SandySprite = FixName(val, "Sandy", "Sprite"), allowedValues: Variables("Sandy", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Sebastian")[0] != Genders("Sebastian")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SebastianMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SebastianMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SebastianGender, setValue: val => Config.SebastianGender = FixName(val, "Sebastian", "Gender"), allowedValues: Genders("Sebastian"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SebastianMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SebastianMaleName" + lang], getValue: () => Config.SebastianName, setValue: val => Config.SebastianName = FixName(val, "Sebastian", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNickname") + FixConf("PreOf") + languagenames["SebastianMaleName" + lang] + FixConf("PostNickname"), tooltip: () => FixConf("ChangeNickname") + FixConf("Of") + languagenames["SebastianMaleName" + lang], getValue: () => Config.SebastianNickname, setValue: val => Config.SebastianNickname = FixName(val, "Sebastian", "Nickname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SebastianMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SebastianMaleName" + lang], getValue: () => Config.SebastianPortrait, setValue: val => Config.SebastianPortrait = FixName(val, "Sebastian", "Portrait"), allowedValues: Variables("Sebastian", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SebastianMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SebastianMaleName" + lang], getValue: () => Config.SebastianSprite, setValue: val => Config.SebastianSprite = FixName(val, "Sebastian", "Sprite"), allowedValues: Variables("Sebastian", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Shane")[0] != Genders("Shane")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ShaneMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ShaneMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ShaneGender, setValue: val => Config.ShaneGender = FixName(val, "Shane", "Gender"), allowedValues: Genders("Shane"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ShaneMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ShaneMaleName" + lang], getValue: () => Config.ShaneName, setValue: val => Config.ShaneName = FixName(val, "Shane", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ShaneMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ShaneMaleName" + lang], getValue: () => Config.ShanePortrait, setValue: val => Config.ShanePortrait = FixName(val, "Shane", "Portrait"), allowedValues: Variables("Shane", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ShaneMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ShaneMaleName" + lang], getValue: () => Config.ShaneSprite, setValue: val => Config.ShaneSprite = FixName(val, "Shane", "Sprite"), allowedValues: Variables("Shane", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Snail")[0] != Genders("Snail")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromM") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheMr") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SnailGender, setValue: val => Config.SnailGender = FixName(val, "Snail", "Gender"), allowedValues: Genders("Snail"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreFromM") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("FromMr") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang], getValue: () => Config.SnailName, setValue: val => Config.SnailName = FixName(val, "Snail", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromM") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromMr") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang], getValue: () => Config.SnailPortrait, setValue: val => Config.SnailPortrait = FixName(val, "Snail", "Portrait"), allowedValues: Variables("Snail", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromM") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromMr") + FixConf("Professor" + villagers["SnailGender"]) + " " + languagenames["SnailMaleName" + lang], getValue: () => Config.SnailSprite, setValue: val => Config.SnailSprite = FixName(val, "Snail", "Sprite"), allowedValues: Variables("Snail", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Vincent")[0] != Genders("Vincent")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["VincentMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["VincentMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.VincentGender, setValue: val => Config.VincentGender = FixName(val, "Vincent", "Gender"), allowedValues: Genders("Vincent"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["VincentMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["VincentMaleName" + lang], getValue: () => Config.VincentName, setValue: val => Config.VincentName = FixName(val, "Vincent", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNickname") + FixConf("PreOf") + languagenames["VincentMaleName" + lang] + FixConf("PostNickname"), tooltip: () => FixConf("ChangeNickname") + FixConf("Of") + languagenames["VincentMaleName" + lang], getValue: () => Config.VincentNickname, setValue: val => Config.VincentNickname = FixName(val, "Vincent", "Nickname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["VincentMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["VincentMaleName" + lang], getValue: () => Config.VincentPortrait, setValue: val => Config.VincentPortrait = FixName(val, "Vincent", "Portrait"), allowedValues: Variables("Vincent", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["VincentMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["VincentMaleName" + lang], getValue: () => Config.VincentSprite, setValue: val => Config.VincentSprite = FixName(val, "Vincent", "Sprite"), allowedValues: Variables("Vincent", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Welwick")[0] != Genders("Welwick")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["WelwickFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["WelwickFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.WelwickGender, setValue: val => Config.WelwickGender = FixName(val, "Welwick", "Gender"), allowedValues: Genders("Welwick"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["WelwickFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["WelwickFemaleName" + lang], getValue: () => Config.WelwickName, setValue: val => Config.WelwickName = FixName(val, "Welwick", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["WelwickFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["WelwickFemaleName" + lang], getValue: () => Config.WelwickSprite, setValue: val => Config.WelwickSprite = FixName(val, "Welwick", "Sprite"), allowedValues: Variables("Welwick", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Willy")[0] != Genders("Willy")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["WillyMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["WillyMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.WillyGender, setValue: val => Config.WillyGender = FixName(val, "Willy", "Gender"), allowedValues: Genders("Willy"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["WillyMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["WillyMaleName" + lang], getValue: () => Config.WillyName, setValue: val => Config.WillyName = FixName(val, "Willy", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["WillyMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["WillyMaleName" + lang], getValue: () => Config.WillyPortrait, setValue: val => Config.WillyPortrait = FixName(val, "Willy", "Portrait"), allowedValues: Variables("Willy", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["WillyMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["WillyMaleName" + lang], getValue: () => Config.WillySprite, setValue: val => Config.WillySprite = FixName(val, "Willy", "Sprite"), allowedValues: Variables("Willy", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Witch")[0] != Genders("Witch")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromF") + FixConf("WizardFemale") + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheF") + FixConf("WizardFemale") + FixConf("ChangeGender"), getValue: () => Config.WitchGender, setValue: val => Config.WitchGender = FixName(val, "Witch", "Gender"), allowedValues: Genders("Witch"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromF") + FixConf("WizardFemale") + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromF") + FixConf("WizardFemale"), getValue: () => Config.WitchSprite, setValue: val => Config.WitchSprite = FixName(val, "Witch", "Sprite"), allowedValues: Variables("Witch", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (Genders("Wizard")[0] != Genders("Wizard")[1])
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("ToTheMWiz") + languagenames["WizardMale" + lang] + FixConf("ChangeGender"), getValue: () => Config.WizardGender, setValue: val => Config.WizardGender = FixName(val, "Wizard", "Gender"), allowedValues: Genders("Wizard"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreFirstname") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostFirstname"), tooltip: () => FixConf("ChangeFirstname") + FixConf("FromMWiz") + languagenames["WizardMale" + lang], getValue: () => Config.WizardFirstname, setValue: val => Config.WizardFirstname = FixName(val, "Wizard", "Firstname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNameWiz") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostNameWiz"), tooltip: () => FixConf("ChangeNameWiz") + FixConf("FromMWiz") + languagenames["WizardMale" + lang], getValue: () => Config.WizardName, setValue: val => Config.WizardName = FixName(val, "Wizard", "Name"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreNickname") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostNickname"), tooltip: () => FixConf("ChangeNickname") + FixConf("FromMWiz") + languagenames["WizardMale" + lang], getValue: () => Config.WizardNickname, setValue: val => Config.WizardNickname = FixName(val, "Wizard", "Nickname"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("FromMWiz") + languagenames["WizardMale" + lang], getValue: () => Config.WizardPortrait, setValue: val => Config.WizardPortrait = FixName(val, "Wizard", "Portrait"), allowedValues: Variables("Wizard", "Portrait"));
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreFromMWiz") + languagenames["WizardMale" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("FromMWiz") + languagenames["WizardMale" + lang], getValue: () => Config.WizardSprite, setValue: val => Config.WizardSprite = FixName(val, "Wizard", "Sprite"), allowedValues: Variables("Wizard", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddSectionTitle(this.ModManifest, text: () => FixConf("ChangeWormsConf"), tooltip: () => FixConf("ChangeWormsText"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + FixConf("Worms") + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + FixConf("TheWorms"), getValue: () => Config.WormsSprite, setValue: val => Config.WormsSprite = FixName(val, "Worms", "Sprite"), allowedValues: Variables("Worms", "Sprite"));
                apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                if (helper.ModRegistry.IsLoaded("FlashShifter.StardewValleyExpandedCP"))
                {
                    apigmcm.AddPage(mod: this.ModManifest, pageId: "SVE", pageTitle: () => "Stardew Valley Expanded");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Alesia")[0] != Genders("Alesia")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AlesiaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AlesiaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AlesiaGender, setValue: val => Config.AlesiaGender = FixName(val, "Alesia", "Gender"), allowedValues: Genders("Alesia"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AlesiaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AlesiaFemaleName" + lang], getValue: () => Config.AlesiaName, setValue: val => Config.AlesiaName = FixName(val, "Alesia", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AlesiaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AlesiaFemaleName" + lang], getValue: () => Config.AlesiaPortrait, setValue: val => Config.AlesiaPortrait = FixName(val, "Alesia", "Portrait"), allowedValues: Variables("Alesia", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AlesiaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AlesiaFemaleName" + lang], getValue: () => Config.AlesiaSprite, setValue: val => Config.AlesiaSprite = FixName(val, "Alesia", "Sprite"), allowedValues: Variables("Alesia", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Andy")[0] != Genders("Andy")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AndyMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AndyMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AndyGender, setValue: val => Config.AndyGender = FixName(val, "Andy", "Gender"), allowedValues: Genders("Andy"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AndyMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AndyMaleName" + lang], getValue: () => Config.AndyName, setValue: val => Config.AndyName = FixName(val, "Andy", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AndyMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AndyMaleName" + lang], getValue: () => Config.AndyPortrait, setValue: val => Config.AndyPortrait = FixName(val, "Andy", "Portrait"), allowedValues: Variables("Andy", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AndyMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AndyMaleName" + lang], getValue: () => Config.AndySprite, setValue: val => Config.AndySprite = FixName(val, "Andy", "Sprite"), allowedValues: Variables("Andy", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Apples")[0] != Genders("Apples")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ApplesFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ApplesFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ApplesGender, setValue: val => Config.ApplesGender = FixName(val, "Apples", "Gender"), allowedValues: Genders("Apples"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ApplesFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ApplesFemaleName" + lang], getValue: () => Config.ApplesName, setValue: val => Config.ApplesName = FixName(val, "Apples", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ApplesFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ApplesFemaleName" + lang], getValue: () => Config.ApplesPortrait, setValue: val => Config.ApplesPortrait = FixName(val, "Apples", "Portrait"), allowedValues: Variables("Apples", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ApplesFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ApplesFemaleName" + lang], getValue: () => Config.ApplesSprite, setValue: val => Config.ApplesSprite = FixName(val, "Apples", "Sprite"), allowedValues: Variables("Apples", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Camilla")[0] != Genders("Camilla")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["CamillaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["CamillaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.CamillaGender, setValue: val => Config.CamillaGender = FixName(val, "Camilla", "Gender"), allowedValues: Genders("Camilla"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["CamillaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["CamillaFemaleName" + lang], getValue: () => Config.CamillaName, setValue: val => Config.CamillaName = FixName(val, "Camilla", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["CamillaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["CamillaFemaleName" + lang], getValue: () => Config.CamillaPortrait, setValue: val => Config.CamillaPortrait = FixName(val, "Camilla", "Portrait"), allowedValues: Variables("Camilla", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["CamillaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["CamillaFemaleName" + lang], getValue: () => Config.CamillaSprite, setValue: val => Config.CamillaSprite = FixName(val, "Camilla", "Sprite"), allowedValues: Variables("Camilla", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Claire")[0] != Genders("Claire")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ClaireFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ClaireFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ClaireGender, setValue: val => Config.ClaireGender = FixName(val, "Claire", "Gender"), allowedValues: Genders("Claire"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ClaireFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ClaireFemaleName" + lang], getValue: () => Config.ClaireName, setValue: val => Config.ClaireName = FixName(val, "Claire", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ClaireFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ClaireFemaleName" + lang], getValue: () => Config.ClairePortrait, setValue: val => Config.ClairePortrait = FixName(val, "Claire", "Portrait"), allowedValues: Variables("Claire", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ClaireFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ClaireFemaleName" + lang], getValue: () => Config.ClaireSprite, setValue: val => Config.ClaireSprite = FixName(val, "Claire", "Sprite"), allowedValues: Variables("Claire", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Dusty")[0] != Genders("Dusty")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["DustyMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["DustyMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.DustyGender, setValue: val => Config.DustyGender = FixName(val, "Dusty", "Gender"), allowedValues: Genders("Dusty"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["DustyMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["DustyMaleName" + lang], getValue: () => Config.DustyName, setValue: val => Config.DustyName = FixName(val, "Dusty", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["DustyMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["DustyMaleName" + lang], getValue: () => Config.DustyPortrait, setValue: val => Config.DustyPortrait = FixName(val, "Dusty", "Portrait"), allowedValues: Variables("Dusty", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["DustyMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["DustyMaleName" + lang], getValue: () => Config.DustySprite, setValue: val => Config.DustySprite = FixName(val, "Dusty", "Sprite"), allowedValues: Variables("Dusty", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Isaac")[0] != Genders("Isaac")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["IsaacMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["IsaacMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.IsaacGender, setValue: val => Config.IsaacGender = FixName(val, "Isaac", "Gender"), allowedValues: Genders("Isaac"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["IsaacMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["IsaacMaleName" + lang], getValue: () => Config.IsaacName, setValue: val => Config.IsaacName = FixName(val, "Isaac", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["IsaacMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["IsaacMaleName" + lang], getValue: () => Config.IsaacPortrait, setValue: val => Config.IsaacPortrait = FixName(val, "Isaac", "Portrait"), allowedValues: Variables("Isaac", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["IsaacMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["IsaacMaleName" + lang], getValue: () => Config.IsaacSprite, setValue: val => Config.IsaacSprite = FixName(val, "Isaac", "Sprite"), allowedValues: Variables("Isaac", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Jadu")[0] != Genders("Jadu")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JaduMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JaduMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JaduGender, setValue: val => Config.JaduGender = FixName(val, "Jadu", "Gender"), allowedValues: Genders("Jadu"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JaduMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JaduMaleName" + lang], getValue: () => Config.JaduName, setValue: val => Config.JaduName = FixName(val, "Jadu", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JaduMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JaduMaleName" + lang], getValue: () => Config.JaduPortrait, setValue: val => Config.JaduPortrait = FixName(val, "Jadu", "Portrait"), allowedValues: Variables("Jadu", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JaduMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JaduMaleName" + lang], getValue: () => Config.JaduSprite, setValue: val => Config.JaduSprite = FixName(val, "Jadu", "Sprite"), allowedValues: Variables("Jadu", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Jolyne")[0] != Genders("Jolyne")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JolyneFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JolyneFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JolyneGender, setValue: val => Config.JolyneGender = FixName(val, "Jolyne", "Gender"), allowedValues: Genders("Jolyne"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JolyneFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JolyneFemaleName" + lang], getValue: () => Config.JolyneName, setValue: val => Config.JolyneName = FixName(val, "Jolyne", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JolyneFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JolyneFemaleName" + lang], getValue: () => Config.JolynePortrait, setValue: val => Config.JolynePortrait = FixName(val, "Jolyne", "Portrait"), allowedValues: Variables("Jolyne", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JolyneFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JolyneFemaleName" + lang], getValue: () => Config.JolyneSprite, setValue: val => Config.JolyneSprite = FixName(val, "Jolyne", "Sprite"), allowedValues: Variables("Jolyne", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Lance")[0] != Genders("Lance")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LanceMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LanceMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LanceGender, setValue: val => Config.LanceGender = FixName(val, "Lance", "Gender"), allowedValues: Genders("Lance"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LanceMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LanceMaleName" + lang], getValue: () => Config.LanceName, setValue: val => Config.LanceName = FixName(val, "Lance", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LanceMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LanceMaleName" + lang], getValue: () => Config.LancePortrait, setValue: val => Config.LancePortrait = FixName(val, "Lance", "Portrait"), allowedValues: Variables("Lance", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LanceMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LanceMaleName" + lang], getValue: () => Config.LanceSprite, setValue: val => Config.LanceSprite = FixName(val, "Lance", "Sprite"), allowedValues: Variables("Lance", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Martin")[0] != Genders("Martin")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MartinMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MartinMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MartinGender, setValue: val => Config.MartinGender = FixName(val, "Martin", "Gender"), allowedValues: Genders("Martin"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MartinMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MartinMaleName" + lang], getValue: () => Config.MartinName, setValue: val => Config.MartinName = FixName(val, "Martin", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MartinMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MartinMaleName" + lang], getValue: () => Config.MartinPortrait, setValue: val => Config.MartinPortrait = FixName(val, "Martin", "Portrait"), allowedValues: Variables("Martin", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MartinMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MartinMaleName" + lang], getValue: () => Config.MartinSprite, setValue: val => Config.MartinSprite = FixName(val, "Martin", "Sprite"), allowedValues: Variables("Martin", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Morgan")[0] != Genders("Morgan")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MorganMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MorganMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MorganGender, setValue: val => Config.MorganGender = FixName(val, "Morgan", "Gender"), allowedValues: Genders("Morgan"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MorganMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MorganMaleName" + lang], getValue: () => Config.MorganName, setValue: val => Config.MorganName = FixName(val, "Morgan", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MorganMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MorganMaleName" + lang], getValue: () => Config.MorganPortrait, setValue: val => Config.MorganPortrait = FixName(val, "Morgan", "Portrait"), allowedValues: Variables("Morgan", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MorganMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MorganMaleName" + lang], getValue: () => Config.MorganSprite, setValue: val => Config.MorganSprite = FixName(val, "Morgan", "Sprite"), allowedValues: Variables("Morgan", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Olivia")[0] != Genders("Olivia")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["OliviaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["OliviaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.OliviaGender, setValue: val => Config.OliviaGender = FixName(val, "Olivia", "Gender"), allowedValues: Genders("Olivia"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["OliviaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["OliviaFemaleName" + lang], getValue: () => Config.OliviaName, setValue: val => Config.OliviaName = FixName(val, "Olivia", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["OliviaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["OliviaFemaleName" + lang], getValue: () => Config.OliviaPortrait, setValue: val => Config.OliviaPortrait = FixName(val, "Olivia", "Portrait"), allowedValues: Variables("Olivia", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["OliviaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["OliviaFemaleName" + lang], getValue: () => Config.OliviaSprite, setValue: val => Config.OliviaSprite = FixName(val, "Olivia", "Sprite"), allowedValues: Variables("Olivia", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Peaches")[0] != Genders("Peaches")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PeachesFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PeachesFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PeachesGender, setValue: val => Config.PeachesGender = FixName(val, "Peaches", "Gender"), allowedValues: Genders("Peaches"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PeachesFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PeachesFemaleName" + lang], getValue: () => Config.PeachesName, setValue: val => Config.PeachesName = FixName(val, "Peaches", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PeachesFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PeachesFemaleName" + lang], getValue: () => Config.PeachesPortrait, setValue: val => Config.PeachesPortrait = FixName(val, "Peaches", "Portrait"), allowedValues: Variables("Peaches", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PeachesFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PeachesFemaleName" + lang], getValue: () => Config.PeachesSprite, setValue: val => Config.PeachesSprite = FixName(val, "Peaches", "Sprite"), allowedValues: Variables("Peaches", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Scarlett")[0] != Genders("Scarlett")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ScarlettFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ScarlettFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ScarlettGender, setValue: val => Config.ScarlettGender = FixName(val, "Scarlett", "Gender"), allowedValues: Genders("Scarlett"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ScarlettFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ScarlettFemaleName" + lang], getValue: () => Config.ScarlettName, setValue: val => Config.ScarlettName = FixName(val, "Scarlett", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ScarlettFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ScarlettFemaleName" + lang], getValue: () => Config.ScarlettPortrait, setValue: val => Config.ScarlettPortrait = FixName(val, "Scarlett", "Portrait"), allowedValues: Variables("Scarlett", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ScarlettFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ScarlettFemaleName" + lang], getValue: () => Config.ScarlettSprite, setValue: val => Config.ScarlettSprite = FixName(val, "Scarlett", "Sprite"), allowedValues: Variables("Scarlett", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Sophia")[0] != Genders("Sophia")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SophiaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SophiaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SophiaGender, setValue: val => Config.SophiaGender = FixName(val, "Sophia", "Gender"), allowedValues: Genders("Sophia"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SophiaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SophiaFemaleName" + lang], getValue: () => Config.SophiaName, setValue: val => Config.SophiaName = FixName(val, "Sophia", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SophiaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SophiaFemaleName" + lang], getValue: () => Config.SophiaPortrait, setValue: val => Config.SophiaPortrait = FixName(val, "Sophia", "Portrait"), allowedValues: Variables("Sophia", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SophiaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SophiaFemaleName" + lang], getValue: () => Config.SophiaSprite, setValue: val => Config.SophiaSprite = FixName(val, "Sophia", "Sprite"), allowedValues: Variables("Sophia", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Susan")[0] != Genders("Susan")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SusanFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SusanFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SusanGender, setValue: val => Config.SusanGender = FixName(val, "Susan", "Gender"), allowedValues: Genders("Susan"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SusanFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SusanFemaleName" + lang], getValue: () => Config.SusanName, setValue: val => Config.SusanName = FixName(val, "Susan", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SusanFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SusanFemaleName" + lang], getValue: () => Config.SusanPortrait, setValue: val => Config.SusanPortrait = FixName(val, "Susan", "Portrait"), allowedValues: Variables("Susan", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SusanFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SusanFemaleName" + lang], getValue: () => Config.SusanSprite, setValue: val => Config.SusanSprite = FixName(val, "Susan", "Sprite"), allowedValues: Variables("Susan", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Victor")[0] != Genders("Victor")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["VictorMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["VictorMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.VictorGender, setValue: val => Config.VictorGender = FixName(val, "Victor", "Gender"), allowedValues: Genders("Victor"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["VictorMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["VictorMaleName" + lang], getValue: () => Config.VictorName, setValue: val => Config.VictorName = FixName(val, "Victor", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["VictorMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["VictorMaleName" + lang], getValue: () => Config.VictorPortrait, setValue: val => Config.VictorPortrait = FixName(val, "Victor", "Portrait"), allowedValues: Variables("Victor", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["VictorMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["VictorMaleName" + lang], getValue: () => Config.VictorSprite, setValue: val => Config.VictorSprite = FixName(val, "Victor", "Sprite"), allowedValues: Variables("Victor", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                }
                if (helper.ModRegistry.IsLoaded("misscoriel.razolyn"))
                {
                    apigmcm.AddPage(mod: this.ModManifest, pageId: "RAZ", pageTitle: () => "Razolyn");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["RazolynName" + lang] + FixConf("PostPortrait"), tooltip: () => "Use Razolyn", getValue: () => Config.RazolynPortrait, setValue: val => Config.RazolynPortrait = FixName(val, "Razolyn", "Portrait"), allowedValues: razolynstringchoices);
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["RazolynName" + lang] + FixConf("PostSprite"), tooltip: () => "Use Razolyn", getValue: () => Config.RazolynSprite, setValue: val => Config.RazolynSprite = FixName(val, "Razolyn", "Sprite"), allowedValues: razolynstringchoices);
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                }
                if (helper.ModRegistry.IsLoaded("Fonz.Ram"))
                {
                    apigmcm.AddPage(mod: this.ModManifest, pageId: "RAM", pageTitle: () => "Romanceable Robin");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("VerRob"), tooltip: () => FixConf("ChoseVerRob"), getValue: () => Config.VeronicaorRobin, setValue: val => Config.VeronicaorRobin = FixName(val, "VeronicaorRobin", ""), allowedValues: verorrob);
                    if (Genders("Veronica")[0] != Genders("Veronica")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["VeronicaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["VeronicaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.VeronicaGender, setValue: val => Config.VeronicaGender = FixName(val, "Veronica", "Gender"), allowedValues: Genders("Veronica"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["VeronicaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["VeronicaFemaleName" + lang], getValue: () => Config.VeronicaName, setValue: val => Config.VeronicaName = FixName(val, "Veronica", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["VeronicaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["VeronicaFemaleName" + lang], getValue: () => Config.VeronicaPortrait, setValue: val => Config.VeronicaPortrait = FixName(val, "Veronica", "Portrait"), allowedValues: Variables("Veronica", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["VeronicaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["VeronicaFemaleName" + lang], getValue: () => Config.VeronicaSprite, setValue: val => Config.VeronicaSprite = FixName(val, "Veronica", "Sprite"), allowedValues: Variables("Veronica", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                }
                if (helper.ModRegistry.IsLoaded("Rafseazz.RSVCP") && false)
                {
                    apigmcm.AddPage(mod: this.ModManifest, pageId: "RSV", pageTitle: () => "Ridgeside Village");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Acorn")[0] != Genders("Acorn")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AcornFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AcornFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AcornGender, setValue: val => Config.AcornGender = FixName(val, "Acorn", "Gender"), allowedValues: Genders("Acorn"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AcornFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AcornFemaleName" + lang], getValue: () => Config.AcornName, setValue: val => Config.AcornName = FixName(val, "Acorn", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AcornFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AcornFemaleName" + lang], getValue: () => Config.AcornPortrait, setValue: val => Config.AcornPortrait = FixName(val, "Acorn", "Portrait"), allowedValues: Variables("Acorn", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AcornFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AcornFemaleName" + lang], getValue: () => Config.AcornSprite, setValue: val => Config.AcornSprite = FixName(val, "Acorn", "Sprite"), allowedValues: Variables("Acorn", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Aguar")[0] != Genders("Aguar")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AguarMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AguarMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AguarGender, setValue: val => Config.AguarGender = FixName(val, "Aguar", "Gender"), allowedValues: Genders("Aguar"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AguarMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AguarMaleName" + lang], getValue: () => Config.AguarName, setValue: val => Config.AguarName = FixName(val, "Aguar", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AguarMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AguarMaleName" + lang], getValue: () => Config.AguarPortrait, setValue: val => Config.AguarPortrait = FixName(val, "Aguar", "Portrait"), allowedValues: Variables("Aguar", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AguarMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AguarMaleName" + lang], getValue: () => Config.AguarSprite, setValue: val => Config.AguarSprite = FixName(val, "Aguar", "Sprite"), allowedValues: Variables("Aguar", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Alissa")[0] != Genders("Alissa")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AlissaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AlissaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AlissaGender, setValue: val => Config.AlissaGender = FixName(val, "Alissa", "Gender"), allowedValues: Genders("Alissa"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AlissaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AlissaFemaleName" + lang], getValue: () => Config.AlissaName, setValue: val => Config.AlissaName = FixName(val, "Alissa", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AlissaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AlissaFemaleName" + lang], getValue: () => Config.AlissaPortrait, setValue: val => Config.AlissaPortrait = FixName(val, "Alissa", "Portrait"), allowedValues: Variables("Alissa", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AlissaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AlissaFemaleName" + lang], getValue: () => Config.AlissaSprite, setValue: val => Config.AlissaSprite = FixName(val, "Alissa", "Sprite"), allowedValues: Variables("Alissa", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Anton")[0] != Genders("Anton")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AntonMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AntonMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AntonGender, setValue: val => Config.AntonGender = FixName(val, "Anton", "Gender"), allowedValues: Genders("Anton"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AntonMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AntonMaleName" + lang], getValue: () => Config.AntonName, setValue: val => Config.AntonName = FixName(val, "Anton", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AntonMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AntonMaleName" + lang], getValue: () => Config.AntonPortrait, setValue: val => Config.AntonPortrait = FixName(val, "Anton", "Portrait"), allowedValues: Variables("Anton", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AntonMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AntonMaleName" + lang], getValue: () => Config.AntonSprite, setValue: val => Config.AntonSprite = FixName(val, "Anton", "Sprite"), allowedValues: Variables("Anton", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Ariah")[0] != Genders("Ariah")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["AriahFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["AriahFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.AriahGender, setValue: val => Config.AriahGender = FixName(val, "Ariah", "Gender"), allowedValues: Genders("Ariah"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["AriahFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["AriahFemaleName" + lang], getValue: () => Config.AriahName, setValue: val => Config.AriahName = FixName(val, "Ariah", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["AriahFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["AriahFemaleName" + lang], getValue: () => Config.AriahPortrait, setValue: val => Config.AriahPortrait = FixName(val, "Ariah", "Portrait"), allowedValues: Variables("Ariah", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["AriahFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["AriahFemaleName" + lang], getValue: () => Config.AriahSprite, setValue: val => Config.AriahSprite = FixName(val, "Ariah", "Sprite"), allowedValues: Variables("Ariah", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Belinda")[0] != Genders("Belinda")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BelindaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BelindaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BelindaGender, setValue: val => Config.BelindaGender = FixName(val, "Belinda", "Gender"), allowedValues: Genders("Belinda"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BelindaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BelindaFemaleName" + lang], getValue: () => Config.BelindaName, setValue: val => Config.BelindaName = FixName(val, "Belinda", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BelindaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BelindaFemaleName" + lang], getValue: () => Config.BelindaPortrait, setValue: val => Config.BelindaPortrait = FixName(val, "Belinda", "Portrait"), allowedValues: Variables("Belinda", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BelindaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BelindaFemaleName" + lang], getValue: () => Config.BelindaSprite, setValue: val => Config.BelindaSprite = FixName(val, "Belinda", "Sprite"), allowedValues: Variables("Belinda", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Bert")[0] != Genders("Bert")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BertMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BertMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BertGender, setValue: val => Config.BertGender = FixName(val, "Bert", "Gender"), allowedValues: Genders("Bert"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BertMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BertMaleName" + lang], getValue: () => Config.BertName, setValue: val => Config.BertName = FixName(val, "Bert", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BertMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BertMaleName" + lang], getValue: () => Config.BertPortrait, setValue: val => Config.BertPortrait = FixName(val, "Bert", "Portrait"), allowedValues: Variables("Bert", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BertMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BertMaleName" + lang], getValue: () => Config.BertSprite, setValue: val => Config.BertSprite = FixName(val, "Bert", "Sprite"), allowedValues: Variables("Bert", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Blair")[0] != Genders("Blair")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BlairFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BlairFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BlairGender, setValue: val => Config.BlairGender = FixName(val, "Blair", "Gender"), allowedValues: Genders("Blair"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BlairFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BlairFemaleName" + lang], getValue: () => Config.BlairName, setValue: val => Config.BlairName = FixName(val, "Blair", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BlairFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BlairFemaleName" + lang], getValue: () => Config.BlairPortrait, setValue: val => Config.BlairPortrait = FixName(val, "Blair", "Portrait"), allowedValues: Variables("Blair", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BlairFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BlairFemaleName" + lang], getValue: () => Config.BlairSprite, setValue: val => Config.BlairSprite = FixName(val, "Blair", "Sprite"), allowedValues: Variables("Blair", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Bliss")[0] != Genders("Bliss")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BlissFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BlissFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BlissGender, setValue: val => Config.BlissGender = FixName(val, "Bliss", "Gender"), allowedValues: Genders("Bliss"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BlissFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BlissFemaleName" + lang], getValue: () => Config.BlissName, setValue: val => Config.BlissName = FixName(val, "Bliss", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BlissFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BlissFemaleName" + lang], getValue: () => Config.BlissPortrait, setValue: val => Config.BlissPortrait = FixName(val, "Bliss", "Portrait"), allowedValues: Variables("Bliss", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BlissFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BlissFemaleName" + lang], getValue: () => Config.BlissSprite, setValue: val => Config.BlissSprite = FixName(val, "Bliss", "Sprite"), allowedValues: Variables("Bliss", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Bryle")[0] != Genders("Bryle")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["BryleMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["BryleMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.BryleGender, setValue: val => Config.BryleGender = FixName(val, "Bryle", "Gender"), allowedValues: Genders("Bryle"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["BryleMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["BryleMaleName" + lang], getValue: () => Config.BryleName, setValue: val => Config.BryleName = FixName(val, "Bryle", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["BryleMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["BryleMaleName" + lang], getValue: () => Config.BrylePortrait, setValue: val => Config.BrylePortrait = FixName(val, "Bryle", "Portrait"), allowedValues: Variables("Bryle", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["BryleMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["BryleMaleName" + lang], getValue: () => Config.BryleSprite, setValue: val => Config.BryleSprite = FixName(val, "Bryle", "Sprite"), allowedValues: Variables("Bryle", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Carmen")[0] != Genders("Carmen")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["CarmenFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["CarmenFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.CarmenGender, setValue: val => Config.CarmenGender = FixName(val, "Carmen", "Gender"), allowedValues: Genders("Carmen"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["CarmenFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["CarmenFemaleName" + lang], getValue: () => Config.CarmenName, setValue: val => Config.CarmenName = FixName(val, "Carmen", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["CarmenFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["CarmenFemaleName" + lang], getValue: () => Config.CarmenPortrait, setValue: val => Config.CarmenPortrait = FixName(val, "Carmen", "Portrait"), allowedValues: Variables("Carmen", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["CarmenFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["CarmenFemaleName" + lang], getValue: () => Config.CarmenSprite, setValue: val => Config.CarmenSprite = FixName(val, "Carmen", "Sprite"), allowedValues: Variables("Carmen", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Corine")[0] != Genders("Corine")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["CorineFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["CorineFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.CorineGender, setValue: val => Config.CorineGender = FixName(val, "Corine", "Gender"), allowedValues: Genders("Corine"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["CorineFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["CorineFemaleName" + lang], getValue: () => Config.CorineName, setValue: val => Config.CorineName = FixName(val, "Corine", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["CorineFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["CorineFemaleName" + lang], getValue: () => Config.CorinePortrait, setValue: val => Config.CorinePortrait = FixName(val, "Corine", "Portrait"), allowedValues: Variables("Corine", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["CorineFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["CorineFemaleName" + lang], getValue: () => Config.CorineSprite, setValue: val => Config.CorineSprite = FixName(val, "Corine", "Sprite"), allowedValues: Variables("Corine", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Daia")[0] != Genders("Daia")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["DaiaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["DaiaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.DaiaGender, setValue: val => Config.DaiaGender = FixName(val, "Daia", "Gender"), allowedValues: Genders("Daia"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["DaiaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["DaiaFemaleName" + lang], getValue: () => Config.DaiaName, setValue: val => Config.DaiaName = FixName(val, "Daia", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["DaiaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["DaiaFemaleName" + lang], getValue: () => Config.DaiaPortrait, setValue: val => Config.DaiaPortrait = FixName(val, "Daia", "Portrait"), allowedValues: Variables("Daia", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["DaiaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["DaiaFemaleName" + lang], getValue: () => Config.DaiaSprite, setValue: val => Config.DaiaSprite = FixName(val, "Daia", "Sprite"), allowedValues: Variables("Daia", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Ezekiel")[0] != Genders("Ezekiel")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["EzekielMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["EzekielMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.EzekielGender, setValue: val => Config.EzekielGender = FixName(val, "Ezekiel", "Gender"), allowedValues: Genders("Ezekiel"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["EzekielMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["EzekielMaleName" + lang], getValue: () => Config.EzekielName, setValue: val => Config.EzekielName = FixName(val, "Ezekiel", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["EzekielMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["EzekielMaleName" + lang], getValue: () => Config.EzekielPortrait, setValue: val => Config.EzekielPortrait = FixName(val, "Ezekiel", "Portrait"), allowedValues: Variables("Ezekiel", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["EzekielMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["EzekielMaleName" + lang], getValue: () => Config.EzekielSprite, setValue: val => Config.EzekielSprite = FixName(val, "Ezekiel", "Sprite"), allowedValues: Variables("Ezekiel", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Faye")[0] != Genders("Faye")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["FayeFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["FayeFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.FayeGender, setValue: val => Config.FayeGender = FixName(val, "Faye", "Gender"), allowedValues: Genders("Faye"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["FayeFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["FayeFemaleName" + lang], getValue: () => Config.FayeName, setValue: val => Config.FayeName = FixName(val, "Faye", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["FayeFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["FayeFemaleName" + lang], getValue: () => Config.FayePortrait, setValue: val => Config.FayePortrait = FixName(val, "Faye", "Portrait"), allowedValues: Variables("Faye", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["FayeFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["FayeFemaleName" + lang], getValue: () => Config.FayeSprite, setValue: val => Config.FayeSprite = FixName(val, "Faye", "Sprite"), allowedValues: Variables("Faye", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Flor")[0] != Genders("Flor")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["FlorFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["FlorFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.FlorGender, setValue: val => Config.FlorGender = FixName(val, "Flor", "Gender"), allowedValues: Genders("Flor"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["FlorFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["FlorFemaleName" + lang], getValue: () => Config.FlorName, setValue: val => Config.FlorName = FixName(val, "Flor", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["FlorFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["FlorFemaleName" + lang], getValue: () => Config.FlorPortrait, setValue: val => Config.FlorPortrait = FixName(val, "Flor", "Portrait"), allowedValues: Variables("Flor", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["FlorFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["FlorFemaleName" + lang], getValue: () => Config.FlorSprite, setValue: val => Config.FlorSprite = FixName(val, "Flor", "Sprite"), allowedValues: Variables("Flor", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Freddie")[0] != Genders("Freddie")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["FreddieMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["FreddieMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.FreddieGender, setValue: val => Config.FreddieGender = FixName(val, "Freddie", "Gender"), allowedValues: Genders("Freddie"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["FreddieMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["FreddieMaleName" + lang], getValue: () => Config.FreddieName, setValue: val => Config.FreddieName = FixName(val, "Freddie", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["FreddieMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["FreddieMaleName" + lang], getValue: () => Config.FreddiePortrait, setValue: val => Config.FreddiePortrait = FixName(val, "Freddie", "Portrait"), allowedValues: Variables("Freddie", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["FreddieMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["FreddieMaleName" + lang], getValue: () => Config.FreddieSprite, setValue: val => Config.FreddieSprite = FixName(val, "Freddie", "Sprite"), allowedValues: Variables("Freddie", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Helen")[0] != Genders("Helen")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["HelenFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["HelenFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.HelenGender, setValue: val => Config.HelenGender = FixName(val, "Helen", "Gender"), allowedValues: Genders("Helen"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["HelenFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["HelenFemaleName" + lang], getValue: () => Config.HelenName, setValue: val => Config.HelenName = FixName(val, "Helen", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["HelenFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["HelenFemaleName" + lang], getValue: () => Config.HelenPortrait, setValue: val => Config.HelenPortrait = FixName(val, "Helen", "Portrait"), allowedValues: Variables("Helen", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["HelenFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["HelenFemaleName" + lang], getValue: () => Config.HelenSprite, setValue: val => Config.HelenSprite = FixName(val, "Helen", "Sprite"), allowedValues: Variables("Helen", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Ian")[0] != Genders("Ian")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["IanMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["IanMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.IanGender, setValue: val => Config.IanGender = FixName(val, "Ian", "Gender"), allowedValues: Genders("Ian"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["IanMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["IanMaleName" + lang], getValue: () => Config.IanName, setValue: val => Config.IanName = FixName(val, "Ian", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["IanMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["IanMaleName" + lang], getValue: () => Config.IanPortrait, setValue: val => Config.IanPortrait = FixName(val, "Ian", "Portrait"), allowedValues: Variables("Ian", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["IanMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["IanMaleName" + lang], getValue: () => Config.IanSprite, setValue: val => Config.IanSprite = FixName(val, "Ian", "Sprite"), allowedValues: Variables("Ian", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Irene")[0] != Genders("Irene")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["IreneFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["IreneFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.IreneGender, setValue: val => Config.IreneGender = FixName(val, "Irene", "Gender"), allowedValues: Genders("Irene"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["IreneFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["IreneFemaleName" + lang], getValue: () => Config.IreneName, setValue: val => Config.IreneName = FixName(val, "Irene", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["IreneFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["IreneFemaleName" + lang], getValue: () => Config.IrenePortrait, setValue: val => Config.IrenePortrait = FixName(val, "Irene", "Portrait"), allowedValues: Variables("Irene", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["IreneFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["IreneFemaleName" + lang], getValue: () => Config.IreneSprite, setValue: val => Config.IreneSprite = FixName(val, "Irene", "Sprite"), allowedValues: Variables("Irene", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Jeric")[0] != Genders("Jeric")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JericMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JericMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JericGender, setValue: val => Config.JericGender = FixName(val, "Jeric", "Gender"), allowedValues: Genders("Jeric"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JericMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JericMaleName" + lang], getValue: () => Config.JericName, setValue: val => Config.JericName = FixName(val, "Jeric", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JericMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JericMaleName" + lang], getValue: () => Config.JericPortrait, setValue: val => Config.JericPortrait = FixName(val, "Jeric", "Portrait"), allowedValues: Variables("Jeric", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JericMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JericMaleName" + lang], getValue: () => Config.JericSprite, setValue: val => Config.JericSprite = FixName(val, "Jeric", "Sprite"), allowedValues: Variables("Jeric", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Jio")[0] != Genders("Jio")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JioMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JioMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JioGender, setValue: val => Config.JioGender = FixName(val, "Jio", "Gender"), allowedValues: Genders("Jio"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JioMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JioMaleName" + lang], getValue: () => Config.JioName, setValue: val => Config.JioName = FixName(val, "Jio", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JioMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JioMaleName" + lang], getValue: () => Config.JioPortrait, setValue: val => Config.JioPortrait = FixName(val, "Jio", "Portrait"), allowedValues: Variables("Jio", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JioMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JioMaleName" + lang], getValue: () => Config.JioSprite, setValue: val => Config.JioSprite = FixName(val, "Jio", "Sprite"), allowedValues: Variables("Jio", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("June")[0] != Genders("June")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["JuneMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["JuneMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.JuneGender, setValue: val => Config.JuneGender = FixName(val, "June", "Gender"), allowedValues: Genders("June"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["JuneMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["JuneMaleName" + lang], getValue: () => Config.JuneName, setValue: val => Config.JuneName = FixName(val, "June", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["JuneMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["JuneMaleName" + lang], getValue: () => Config.JunePortrait, setValue: val => Config.JunePortrait = FixName(val, "June", "Portrait"), allowedValues: Variables("June", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["JuneMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["JuneMaleName" + lang], getValue: () => Config.JuneSprite, setValue: val => Config.JuneSprite = FixName(val, "June", "Sprite"), allowedValues: Variables("June", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Keahi")[0] != Genders("Keahi")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KeahiMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KeahiMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KeahiGender, setValue: val => Config.KeahiGender = FixName(val, "Keahi", "Gender"), allowedValues: Genders("Keahi"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KeahiMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KeahiMaleName" + lang], getValue: () => Config.KeahiName, setValue: val => Config.KeahiName = FixName(val, "Keahi", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KeahiMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KeahiMaleName" + lang], getValue: () => Config.KeahiPortrait, setValue: val => Config.KeahiPortrait = FixName(val, "Keahi", "Portrait"), allowedValues: Variables("Keahi", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KeahiMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KeahiMaleName" + lang], getValue: () => Config.KeahiSprite, setValue: val => Config.KeahiSprite = FixName(val, "Keahi", "Sprite"), allowedValues: Variables("Keahi", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Kenneth")[0] != Genders("Kenneth")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KennethMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KennethMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KennethGender, setValue: val => Config.KennethGender = FixName(val, "Kenneth", "Gender"), allowedValues: Genders("Kenneth"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KennethMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KennethMaleName" + lang], getValue: () => Config.KennethName, setValue: val => Config.KennethName = FixName(val, "Kenneth", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KennethMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KennethMaleName" + lang], getValue: () => Config.KennethPortrait, setValue: val => Config.KennethPortrait = FixName(val, "Kenneth", "Portrait"), allowedValues: Variables("Kenneth", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KennethMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KennethMaleName" + lang], getValue: () => Config.KennethSprite, setValue: val => Config.KennethSprite = FixName(val, "Kenneth", "Sprite"), allowedValues: Variables("Kenneth", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Kiarra")[0] != Genders("Kiarra")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KiarraFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KiarraFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KiarraGender, setValue: val => Config.KiarraGender = FixName(val, "Kiarra", "Gender"), allowedValues: Genders("Kiarra"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KiarraFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KiarraFemaleName" + lang], getValue: () => Config.KiarraName, setValue: val => Config.KiarraName = FixName(val, "Kiarra", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KiarraFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KiarraFemaleName" + lang], getValue: () => Config.KiarraPortrait, setValue: val => Config.KiarraPortrait = FixName(val, "Kiarra", "Portrait"), allowedValues: Variables("Kiarra", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KiarraFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KiarraFemaleName" + lang], getValue: () => Config.KiarraSprite, setValue: val => Config.KiarraSprite = FixName(val, "Kiarra", "Sprite"), allowedValues: Variables("Kiarra", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Kimpoi")[0] != Genders("Kimpoi")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KimpoiMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KimpoiMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KimpoiGender, setValue: val => Config.KimpoiGender = FixName(val, "Kimpoi", "Gender"), allowedValues: Genders("Kimpoi"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KimpoiMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KimpoiMaleName" + lang], getValue: () => Config.KimpoiName, setValue: val => Config.KimpoiName = FixName(val, "Kimpoi", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KimpoiMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KimpoiMaleName" + lang], getValue: () => Config.KimpoiPortrait, setValue: val => Config.KimpoiPortrait = FixName(val, "Kimpoi", "Portrait"), allowedValues: Variables("Kimpoi", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KimpoiMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KimpoiMaleName" + lang], getValue: () => Config.KimpoiSprite, setValue: val => Config.KimpoiSprite = FixName(val, "Kimpoi", "Sprite"), allowedValues: Variables("Kimpoi", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Kiwi")[0] != Genders("Kiwi")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["KiwiFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["KiwiFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.KiwiGender, setValue: val => Config.KiwiGender = FixName(val, "Kiwi", "Gender"), allowedValues: Genders("Kiwi"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["KiwiFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["KiwiFemaleName" + lang], getValue: () => Config.KiwiName, setValue: val => Config.KiwiName = FixName(val, "Kiwi", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["KiwiFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["KiwiFemaleName" + lang], getValue: () => Config.KiwiPortrait, setValue: val => Config.KiwiPortrait = FixName(val, "Kiwi", "Portrait"), allowedValues: Variables("Kiwi", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["KiwiFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["KiwiFemaleName" + lang], getValue: () => Config.KiwiSprite, setValue: val => Config.KiwiSprite = FixName(val, "Kiwi", "Sprite"), allowedValues: Variables("Kiwi", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Lenny")[0] != Genders("Lenny")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LennyFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LennyFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LennyGender, setValue: val => Config.LennyGender = FixName(val, "Lenny", "Gender"), allowedValues: Genders("Lenny"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LennyFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LennyFemaleName" + lang], getValue: () => Config.LennyName, setValue: val => Config.LennyName = FixName(val, "Lenny", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LennyFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LennyFemaleName" + lang], getValue: () => Config.LennyPortrait, setValue: val => Config.LennyPortrait = FixName(val, "Lenny", "Portrait"), allowedValues: Variables("Lenny", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LennyFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LennyFemaleName" + lang], getValue: () => Config.LennySprite, setValue: val => Config.LennySprite = FixName(val, "Lenny", "Sprite"), allowedValues: Variables("Lenny", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Lola")[0] != Genders("Lola")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LolaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LolaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LolaGender, setValue: val => Config.LolaGender = FixName(val, "Lola", "Gender"), allowedValues: Genders("Lola"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LolaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LolaFemaleName" + lang], getValue: () => Config.LolaName, setValue: val => Config.LolaName = FixName(val, "Lola", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LolaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LolaFemaleName" + lang], getValue: () => Config.LolaPortrait, setValue: val => Config.LolaPortrait = FixName(val, "Lola", "Portrait"), allowedValues: Variables("Lola", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LolaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LolaFemaleName" + lang], getValue: () => Config.LolaSprite, setValue: val => Config.LolaSprite = FixName(val, "Lola", "Sprite"), allowedValues: Variables("Lola", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Lorenzo")[0] != Genders("Lorenzo")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LorenzoMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LorenzoMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LorenzoGender, setValue: val => Config.LorenzoGender = FixName(val, "Lorenzo", "Gender"), allowedValues: Genders("Lorenzo"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LorenzoMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LorenzoMaleName" + lang], getValue: () => Config.LorenzoName, setValue: val => Config.LorenzoName = FixName(val, "Lorenzo", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LorenzoMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LorenzoMaleName" + lang], getValue: () => Config.LorenzoPortrait, setValue: val => Config.LorenzoPortrait = FixName(val, "Lorenzo", "Portrait"), allowedValues: Variables("Lorenzo", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LorenzoMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LorenzoMaleName" + lang], getValue: () => Config.LorenzoSprite, setValue: val => Config.LorenzoSprite = FixName(val, "Lorenzo", "Sprite"), allowedValues: Variables("Lorenzo", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Louie")[0] != Genders("Louie")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["LouieMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["LouieMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.LouieGender, setValue: val => Config.LouieGender = FixName(val, "Louie", "Gender"), allowedValues: Genders("Louie"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["LouieMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["LouieMaleName" + lang], getValue: () => Config.LouieName, setValue: val => Config.LouieName = FixName(val, "Louie", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["LouieMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["LouieMaleName" + lang], getValue: () => Config.LouiePortrait, setValue: val => Config.LouiePortrait = FixName(val, "Louie", "Portrait"), allowedValues: Variables("Louie", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["LouieMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["LouieMaleName" + lang], getValue: () => Config.LouieSprite, setValue: val => Config.LouieSprite = FixName(val, "Louie", "Sprite"), allowedValues: Variables("Louie", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Maddie")[0] != Genders("Maddie")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MaddieFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MaddieFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MaddieGender, setValue: val => Config.MaddieGender = FixName(val, "Maddie", "Gender"), allowedValues: Genders("Maddie"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MaddieFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MaddieFemaleName" + lang], getValue: () => Config.MaddieName, setValue: val => Config.MaddieName = FixName(val, "Maddie", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MaddieFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MaddieFemaleName" + lang], getValue: () => Config.MaddiePortrait, setValue: val => Config.MaddiePortrait = FixName(val, "Maddie", "Portrait"), allowedValues: Variables("Maddie", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MaddieFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MaddieFemaleName" + lang], getValue: () => Config.MaddieSprite, setValue: val => Config.MaddieSprite = FixName(val, "Maddie", "Sprite"), allowedValues: Variables("Maddie", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Maive")[0] != Genders("Maive")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MaiveFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MaiveFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MaiveGender, setValue: val => Config.MaiveGender = FixName(val, "Maive", "Gender"), allowedValues: Genders("Maive"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MaiveFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MaiveFemaleName" + lang], getValue: () => Config.MaiveName, setValue: val => Config.MaiveName = FixName(val, "Maive", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MaiveFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MaiveFemaleName" + lang], getValue: () => Config.MaivePortrait, setValue: val => Config.MaivePortrait = FixName(val, "Maive", "Portrait"), allowedValues: Variables("Maive", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MaiveFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MaiveFemaleName" + lang], getValue: () => Config.MaiveSprite, setValue: val => Config.MaiveSprite = FixName(val, "Maive", "Sprite"), allowedValues: Variables("Maive", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Malaya")[0] != Genders("Malaya")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["MalayaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["MalayaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.MalayaGender, setValue: val => Config.MalayaGender = FixName(val, "Malaya", "Gender"), allowedValues: Genders("Malaya"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["MalayaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["MalayaFemaleName" + lang], getValue: () => Config.MalayaName, setValue: val => Config.MalayaName = FixName(val, "Malaya", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["MalayaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["MalayaFemaleName" + lang], getValue: () => Config.MalayaPortrait, setValue: val => Config.MalayaPortrait = FixName(val, "Malaya", "Portrait"), allowedValues: Variables("Malaya", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["MalayaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["MalayaFemaleName" + lang], getValue: () => Config.MalayaSprite, setValue: val => Config.MalayaSprite = FixName(val, "Malaya", "Sprite"), allowedValues: Variables("Malaya", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Naomi")[0] != Genders("Naomi")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["NaomiFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["NaomiFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.NaomiGender, setValue: val => Config.NaomiGender = FixName(val, "Naomi", "Gender"), allowedValues: Genders("Naomi"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["NaomiFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["NaomiFemaleName" + lang], getValue: () => Config.NaomiName, setValue: val => Config.NaomiName = FixName(val, "Naomi", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["NaomiFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["NaomiFemaleName" + lang], getValue: () => Config.NaomiPortrait, setValue: val => Config.NaomiPortrait = FixName(val, "Naomi", "Portrait"), allowedValues: Variables("Naomi", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["NaomiFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["NaomiFemaleName" + lang], getValue: () => Config.NaomiSprite, setValue: val => Config.NaomiSprite = FixName(val, "Naomi", "Sprite"), allowedValues: Variables("Naomi", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Olga")[0] != Genders("Olga")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["OlgaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["OlgaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.OlgaGender, setValue: val => Config.OlgaGender = FixName(val, "Olga", "Gender"), allowedValues: Genders("Olga"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["OlgaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["OlgaFemaleName" + lang], getValue: () => Config.OlgaName, setValue: val => Config.OlgaName = FixName(val, "Olga", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["OlgaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["OlgaFemaleName" + lang], getValue: () => Config.OlgaPortrait, setValue: val => Config.OlgaPortrait = FixName(val, "Olga", "Portrait"), allowedValues: Variables("Olga", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["OlgaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["OlgaFemaleName" + lang], getValue: () => Config.OlgaSprite, setValue: val => Config.OlgaSprite = FixName(val, "Olga", "Sprite"), allowedValues: Variables("Olga", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Paula")[0] != Genders("Paula")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PaulaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PaulaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PaulaGender, setValue: val => Config.PaulaGender = FixName(val, "Paula", "Gender"), allowedValues: Genders("Paula"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PaulaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PaulaFemaleName" + lang], getValue: () => Config.PaulaName, setValue: val => Config.PaulaName = FixName(val, "Paula", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PaulaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PaulaFemaleName" + lang], getValue: () => Config.PaulaPortrait, setValue: val => Config.PaulaPortrait = FixName(val, "Paula", "Portrait"), allowedValues: Variables("Paula", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PaulaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PaulaFemaleName" + lang], getValue: () => Config.PaulaSprite, setValue: val => Config.PaulaSprite = FixName(val, "Paula", "Sprite"), allowedValues: Variables("Paula", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Philip")[0] != Genders("Philip")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PhilipMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PhilipMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PhilipGender, setValue: val => Config.PhilipGender = FixName(val, "Philip", "Gender"), allowedValues: Genders("Philip"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PhilipMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PhilipMaleName" + lang], getValue: () => Config.PhilipName, setValue: val => Config.PhilipName = FixName(val, "Philip", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PhilipMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PhilipMaleName" + lang], getValue: () => Config.PhilipPortrait, setValue: val => Config.PhilipPortrait = FixName(val, "Philip", "Portrait"), allowedValues: Variables("Philip", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PhilipMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PhilipMaleName" + lang], getValue: () => Config.PhilipSprite, setValue: val => Config.PhilipSprite = FixName(val, "Philip", "Sprite"), allowedValues: Variables("Philip", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Pika")[0] != Genders("Pika")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PikaMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PikaMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PikaGender, setValue: val => Config.PikaGender = FixName(val, "Pika", "Gender"), allowedValues: Genders("Pika"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PikaMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PikaMaleName" + lang], getValue: () => Config.PikaName, setValue: val => Config.PikaName = FixName(val, "Pika", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PikaMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PikaMaleName" + lang], getValue: () => Config.PikaPortrait, setValue: val => Config.PikaPortrait = FixName(val, "Pika", "Portrait"), allowedValues: Variables("Pika", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PikaMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PikaMaleName" + lang], getValue: () => Config.PikaSprite, setValue: val => Config.PikaSprite = FixName(val, "Pika", "Sprite"), allowedValues: Variables("Pika", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Pipo")[0] != Genders("Pipo")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["PipoMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["PipoMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.PipoGender, setValue: val => Config.PipoGender = FixName(val, "Pipo", "Gender"), allowedValues: Genders("Pipo"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["PipoMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["PipoMaleName" + lang], getValue: () => Config.PipoName, setValue: val => Config.PipoName = FixName(val, "Pipo", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["PipoMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["PipoMaleName" + lang], getValue: () => Config.PipoPortrait, setValue: val => Config.PipoPortrait = FixName(val, "Pipo", "Portrait"), allowedValues: Variables("Pipo", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["PipoMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["PipoMaleName" + lang], getValue: () => Config.PipoSprite, setValue: val => Config.PipoSprite = FixName(val, "Pipo", "Sprite"), allowedValues: Variables("Pipo", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Raeriyala")[0] != Genders("Raeriyala")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["RaeriyalaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["RaeriyalaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.RaeriyalaGender, setValue: val => Config.RaeriyalaGender = FixName(val, "Raeriyala", "Gender"), allowedValues: Genders("Raeriyala"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["RaeriyalaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["RaeriyalaFemaleName" + lang], getValue: () => Config.RaeriyalaName, setValue: val => Config.RaeriyalaName = FixName(val, "Raeriyala", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["RaeriyalaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["RaeriyalaFemaleName" + lang], getValue: () => Config.RaeriyalaPortrait, setValue: val => Config.RaeriyalaPortrait = FixName(val, "Raeriyala", "Portrait"), allowedValues: Variables("Raeriyala", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["RaeriyalaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["RaeriyalaFemaleName" + lang], getValue: () => Config.RaeriyalaSprite, setValue: val => Config.RaeriyalaSprite = FixName(val, "Raeriyala", "Sprite"), allowedValues: Variables("Raeriyala", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Richard")[0] != Genders("Richard")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["RichardMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["RichardMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.RichardGender, setValue: val => Config.RichardGender = FixName(val, "Richard", "Gender"), allowedValues: Genders("Richard"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["RichardMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["RichardMaleName" + lang], getValue: () => Config.RichardName, setValue: val => Config.RichardName = FixName(val, "Richard", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["RichardMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["RichardMaleName" + lang], getValue: () => Config.RichardPortrait, setValue: val => Config.RichardPortrait = FixName(val, "Richard", "Portrait"), allowedValues: Variables("Richard", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["RichardMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["RichardMaleName" + lang], getValue: () => Config.RichardSprite, setValue: val => Config.RichardSprite = FixName(val, "Richard", "Sprite"), allowedValues: Variables("Richard", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Sari")[0] != Genders("Sari")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SariFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SariFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SariGender, setValue: val => Config.SariGender = FixName(val, "Sari", "Gender"), allowedValues: Genders("Sari"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SariFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SariFemaleName" + lang], getValue: () => Config.SariName, setValue: val => Config.SariName = FixName(val, "Sari", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SariFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SariFemaleName" + lang], getValue: () => Config.SariPortrait, setValue: val => Config.SariPortrait = FixName(val, "Sari", "Portrait"), allowedValues: Variables("Sari", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SariFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SariFemaleName" + lang], getValue: () => Config.SariSprite, setValue: val => Config.SariSprite = FixName(val, "Sari", "Sprite"), allowedValues: Variables("Sari", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Sean")[0] != Genders("Sean")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SeanMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SeanMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SeanGender, setValue: val => Config.SeanGender = FixName(val, "Sean", "Gender"), allowedValues: Genders("Sean"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SeanMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SeanMaleName" + lang], getValue: () => Config.SeanName, setValue: val => Config.SeanName = FixName(val, "Sean", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SeanMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SeanMaleName" + lang], getValue: () => Config.SeanPortrait, setValue: val => Config.SeanPortrait = FixName(val, "Sean", "Portrait"), allowedValues: Variables("Sean", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SeanMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SeanMaleName" + lang], getValue: () => Config.SeanSprite, setValue: val => Config.SeanSprite = FixName(val, "Sean", "Sprite"), allowedValues: Variables("Sean", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Shanice")[0] != Genders("Shanice")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ShaniceFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ShaniceFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ShaniceGender, setValue: val => Config.ShaniceGender = FixName(val, "Shanice", "Gender"), allowedValues: Genders("Shanice"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ShaniceFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ShaniceFemaleName" + lang], getValue: () => Config.ShaniceName, setValue: val => Config.ShaniceName = FixName(val, "Shanice", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ShaniceFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ShaniceFemaleName" + lang], getValue: () => Config.ShanicePortrait, setValue: val => Config.ShanicePortrait = FixName(val, "Shanice", "Portrait"), allowedValues: Variables("Shanice", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ShaniceFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ShaniceFemaleName" + lang], getValue: () => Config.ShaniceSprite, setValue: val => Config.ShaniceSprite = FixName(val, "Shanice", "Sprite"), allowedValues: Variables("Shanice", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Shiro")[0] != Genders("Shiro")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ShiroMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ShiroMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ShiroGender, setValue: val => Config.ShiroGender = FixName(val, "Shiro", "Gender"), allowedValues: Genders("Shiro"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ShiroMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ShiroMaleName" + lang], getValue: () => Config.ShiroName, setValue: val => Config.ShiroName = FixName(val, "Shiro", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ShiroMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ShiroMaleName" + lang], getValue: () => Config.ShiroPortrait, setValue: val => Config.ShiroPortrait = FixName(val, "Shiro", "Portrait"), allowedValues: Variables("Shiro", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ShiroMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ShiroMaleName" + lang], getValue: () => Config.ShiroSprite, setValue: val => Config.ShiroSprite = FixName(val, "Shiro", "Sprite"), allowedValues: Variables("Shiro", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Sonny")[0] != Genders("Sonny")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["SonnyMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["SonnyMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.SonnyGender, setValue: val => Config.SonnyGender = FixName(val, "Sonny", "Gender"), allowedValues: Genders("Sonny"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["SonnyMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["SonnyMaleName" + lang], getValue: () => Config.SonnyName, setValue: val => Config.SonnyName = FixName(val, "Sonny", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["SonnyMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["SonnyMaleName" + lang], getValue: () => Config.SonnyPortrait, setValue: val => Config.SonnyPortrait = FixName(val, "Sonny", "Portrait"), allowedValues: Variables("Sonny", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["SonnyMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["SonnyMaleName" + lang], getValue: () => Config.SonnySprite, setValue: val => Config.SonnySprite = FixName(val, "Sonny", "Sprite"), allowedValues: Variables("Sonny", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Torts")[0] != Genders("Torts")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["TortsMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["TortsMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.TortsGender, setValue: val => Config.TortsGender = FixName(val, "Torts", "Gender"), allowedValues: Genders("Torts"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["TortsMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["TortsMaleName" + lang], getValue: () => Config.TortsName, setValue: val => Config.TortsName = FixName(val, "Torts", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["TortsMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["TortsMaleName" + lang], getValue: () => Config.TortsPortrait, setValue: val => Config.TortsPortrait = FixName(val, "Torts", "Portrait"), allowedValues: Variables("Torts", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["TortsMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["TortsMaleName" + lang], getValue: () => Config.TortsSprite, setValue: val => Config.TortsSprite = FixName(val, "Torts", "Sprite"), allowedValues: Variables("Torts", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Trinnie")[0] != Genders("Trinnie")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["TrinnieFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["TrinnieFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.TrinnieGender, setValue: val => Config.TrinnieGender = FixName(val, "Trinnie", "Gender"), allowedValues: Genders("Trinnie"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["TrinnieFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["TrinnieFemaleName" + lang], getValue: () => Config.TrinnieName, setValue: val => Config.TrinnieName = FixName(val, "Trinnie", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["TrinnieFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["TrinnieFemaleName" + lang], getValue: () => Config.TrinniePortrait, setValue: val => Config.TrinniePortrait = FixName(val, "Trinnie", "Portrait"), allowedValues: Variables("Trinnie", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["TrinnieFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["TrinnieFemaleName" + lang], getValue: () => Config.TrinnieSprite, setValue: val => Config.TrinnieSprite = FixName(val, "Trinnie", "Sprite"), allowedValues: Variables("Trinnie", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Undreya")[0] != Genders("Undreya")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["UndreyaFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["UndreyaFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.UndreyaGender, setValue: val => Config.UndreyaGender = FixName(val, "Undreya", "Gender"), allowedValues: Genders("Undreya"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["UndreyaFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["UndreyaFemaleName" + lang], getValue: () => Config.UndreyaName, setValue: val => Config.UndreyaName = FixName(val, "Undreya", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["UndreyaFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["UndreyaFemaleName" + lang], getValue: () => Config.UndreyaPortrait, setValue: val => Config.UndreyaPortrait = FixName(val, "Undreya", "Portrait"), allowedValues: Variables("Undreya", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["UndreyaFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["UndreyaFemaleName" + lang], getValue: () => Config.UndreyaSprite, setValue: val => Config.UndreyaSprite = FixName(val, "Undreya", "Sprite"), allowedValues: Variables("Undreya", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Ysabelle")[0] != Genders("Ysabelle")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["YsabelleFemaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["YsabelleFemaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.YsabelleGender, setValue: val => Config.YsabelleGender = FixName(val, "Ysabelle", "Gender"), allowedValues: Genders("Ysabelle"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["YsabelleFemaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["YsabelleFemaleName" + lang], getValue: () => Config.YsabelleName, setValue: val => Config.YsabelleName = FixName(val, "Ysabelle", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["YsabelleFemaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["YsabelleFemaleName" + lang], getValue: () => Config.YsabellePortrait, setValue: val => Config.YsabellePortrait = FixName(val, "Ysabelle", "Portrait"), allowedValues: Variables("Ysabelle", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["YsabelleFemaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["YsabelleFemaleName" + lang], getValue: () => Config.YsabelleSprite, setValue: val => Config.YsabelleSprite = FixName(val, "Ysabelle", "Sprite"), allowedValues: Variables("Ysabelle", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Yuuma")[0] != Genders("Yuuma")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["YuumaMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["YuumaMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.YuumaGender, setValue: val => Config.YuumaGender = FixName(val, "Yuuma", "Gender"), allowedValues: Genders("Yuuma"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["YuumaMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["YuumaMaleName" + lang], getValue: () => Config.YuumaName, setValue: val => Config.YuumaName = FixName(val, "Yuuma", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["YuumaMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["YuumaMaleName" + lang], getValue: () => Config.YuumaPortrait, setValue: val => Config.YuumaPortrait = FixName(val, "Yuuma", "Portrait"), allowedValues: Variables("Yuuma", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["YuumaMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["YuumaMaleName" + lang], getValue: () => Config.YuumaSprite, setValue: val => Config.YuumaSprite = FixName(val, "Yuuma", "Sprite"), allowedValues: Variables("Yuuma", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                    if (Genders("Zayne")[0] != Genders("Zayne")[1])
                        apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreGender") + FixConf("PreOf") + languagenames["ZayneMaleName" + lang] + FixConf("PostGender"), tooltip: () => FixConf("SetGender") + FixConf("To") + languagenames["ZayneMaleName" + lang] + FixConf("ChangeGender"), getValue: () => Config.ZayneGender, setValue: val => Config.ZayneGender = FixName(val, "Zayne", "Gender"), allowedValues: Genders("Zayne"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreName") + FixConf("PreOf") + languagenames["ZayneMaleName" + lang] + FixConf("PostName"), tooltip: () => FixConf("ChangeName") + FixConf("Of") + languagenames["ZayneMaleName" + lang], getValue: () => Config.ZayneName, setValue: val => Config.ZayneName = FixName(val, "Zayne", "Name"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PrePortrait") + FixConf("PreOf") + languagenames["ZayneMaleName" + lang] + FixConf("PostPortrait"), tooltip: () => FixConf("ChosePortrait") + FixConf("Of") + languagenames["ZayneMaleName" + lang], getValue: () => Config.ZaynePortrait, setValue: val => Config.ZaynePortrait = FixName(val, "Zayne", "Portrait"), allowedValues: Variables("Zayne", "Portrait"));
                    apigmcm.AddTextOption(mod: this.ModManifest, name: () => FixConf("PreSprite") + FixConf("PreOf") + languagenames["ZayneMaleName" + lang] + FixConf("PostSprite"), tooltip: () => FixConf("ChoseSprite") + FixConf("Of") + languagenames["ZayneMaleName" + lang], getValue: () => Config.ZayneSprite, setValue: val => Config.ZayneSprite = FixName(val, "Zayne", "Sprite"), allowedValues: Variables("Zayne", "Sprite"));
                    apigmcm.AddSectionTitle(mod: this.ModManifest, text: () => "");
                }
            }
            apicp.RegisterToken(this.ModManifest, "Villager", new Villager());
            apicp.RegisterToken(this.ModManifest, "Word", new Word());
            apicp.RegisterToken(this.ModManifest, "Language", () =>
            {
                if (islangready)
                    return new[] { LocalizedContentManager.CurrentLanguageCode.ToString() };
                if (SaveGame.loaded?.player != null)
                    return new[] { LocalizedContentManager.CurrentLanguageCode.ToString() };
                return null;
            });
        }
    }
}