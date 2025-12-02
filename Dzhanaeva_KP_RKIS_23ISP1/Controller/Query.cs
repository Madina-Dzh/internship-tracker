using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using System.Data;
using System.Windows.Forms;

namespace Dzhanaeva_KP_RKIS_23ISP1.Controller
{
    class Query
    {
        SQLiteConnection connection;
        SQLiteCommand command;
        SQLiteDataAdapter dataAdapter;
        DataTable buferTable;

        static string totalInternship = @"SELECT I.internship_code AS Номер, S.FIO AS Студент, S.Shifr_gr AS Группа, O.title AS Организация, U.code AS Код_предмета, T.FIO AS Преподаватель,  P.start_date AS Дата_начала, P.end_date AS Дата_окончания, I.assessment AS Оценка, I.internship_status AS Статус, U.title AS Предмет, I.note AS Заметки, P.practice_code AS Практика, O.organization_code AS ОргКод, I.report AS Отчёт
FROM Internship I INNER JOIN Practice P ON P.practice_code = I.practice_code INNER JOIN Student S ON I.student_code = S.Nom_stud LEFT JOIN Organization O ON I.organization_code = O.organization_code INNER JOIN subjects_in_cycle U ON U.id = P.subject_code LEFT JOIN Teacher T ON P.teacher = T.Tab_nom";
        static string totalSpeciality = @"SELECT Shifr_spec AS Шифр, Nazvanie AS Название, Sokrashenie AS Сокращение, Srok_obych AS Срок_обучения
                                          FROM Speciality";
        static string totalOrganization = @"SELECT O.organization_code AS Номер, O.title AS Название, O.address AS Адрес, O.contact_person AS Контактное_лицо, O.phone_number AS Телефон, C.start_date AS Дата_начала, C.end_date AS Дата_конца, C.contract_code AS Контракт
                                            FROM Organization O LEFT JOIN Contract C ON C.organization_code = O.organization_code";
        static string totalTeacher = @"SELECT T.Tab_nom AS Табельный_номер, T.FIO AS ФИО, T.Data_rojd AS Дата_рождения, J.Nazvanie AS Должность, T.Pol AS Пол, T.Tip_prep AS Тип, T.Data_tryd AS Дата_трудоустройства, T.Nom_tel AS Телефон, T.Adress AS Адрес
                                       FROM Teacher T INNER JOIN JobTitle J ON J.Kod_doljn = T.Kod_doljn";
        static string totalModule = @"SELECT id AS Номер, name AS Название, code AS Код
                                      FROM module_in_cycle";
        static string totalPractice = @"SELECT P.practice_code AS Номер, S.code AS Код_предмета, S.title AS Предмет, P.start_date AS Дата_начала, P.end_date AS Дата_конца, T.FIO AS Преподаватель
FROM Practice P INNER JOIN Teacher T ON P.teacher = T.Tab_nom INNER JOIN subjects_in_cycle S ON S.id = P.subject_code";



        // Конструктор для открытия соединения
        public Query(string conn)
        {
            connection = new SQLiteConnection(conn);
            connection.Open();
        }

        // Для вывода основной таблицы Internship
        public DataTable SelectTotal(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalInternship + condition;

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы Специальность
        public DataTable SelectSpec(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalSpeciality + condition;

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Создание контракта
        public void ModifyContract(int mode, string org, string start, string end, string contract)
        {
            string queryModify = "";
            switch (mode)
            {
                case 0:
                    queryModify = "INSERT INTO Contract (organization_code, start_date, end_date) VALUES (@org, @start, @end)";
                    break;
                case 1:
                    queryModify = "UPDATE Contract SET organization_code = @org, start_date = @start, end_date = @end WHERE contract_code = @contract";
                    break;
            }

            command = new SQLiteCommand(queryModify, connection);

            command.Parameters.AddWithValue("@org", org);
            command.Parameters.AddWithValue("@start", start);
            command.Parameters.AddWithValue("@end", end);
            command.Parameters.AddWithValue("@contract", contract);

            command.ExecuteNonQuery();
        }

        // Соединение праткики и кода предмета
        public DataTable PracticeSubject()
        {
            buferTable = new DataTable();
            string query = "SELECT P.practice_code AS Практика, S.code AS Предмет FROM Practice P INNER JOIN subjects_in_cycle S ON S.id = P.subject_code";
            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы Организация
        public DataTable SelectOrg(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalOrganization + condition;

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы Преподаватель
        public DataTable SelectTeach(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalTeacher + condition + " ORDER BY T.FIO";

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы Модуль
        public DataTable SelectModule(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalModule + condition;

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы Контракт (Для проверки при удалении организации)
        public DataTable SelectContract(string idCont)
        {
            buferTable = new DataTable();
            string querytotal = $"SELECT contract_code, organization_code FROM Contract WHERE organization_code = {idCont}";

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для выборки таблицы ПрохождениеПрактики (Для проверки при удалении организации)
        public DataTable SelectInternship(string idCont)
        {
            buferTable = new DataTable();
            string querytotal = $"SELECT internship_code, organization_code FROM Internship WHERE organization_code = {idCont}";

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Для просмотра Практик
        public DataTable SelectPractice(string condition = "")
        {
            buferTable = new DataTable();
            string querytotal = totalPractice + condition;

            dataAdapter = new SQLiteDataAdapter(querytotal, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Таблица предмет
        public DataTable SelectSubject()
        {
            buferTable = new DataTable();
            string queryTovar = "SELECT code, id, title FROM subjects_in_cycle WHERE code LIKE 'ПП.%' OR code LIKE 'ПДП%'ORDER BY code";
            dataAdapter = new SQLiteDataAdapter(queryTovar, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }


        // Модификация организации
        public void ModifyOrganization(int mode, string id, string title, string address, string person, string phone)
        {
            string queryModify = "";
            switch (mode)
            {
                case 0:
                    queryModify = "INSERT INTO Organization (title, address, contact_person, phone_number) VALUES (@title, @address, @person, @phone)";
                    break;
                case 1:
                    queryModify = "UPDATE Organization SET title = @title, address = @address, contact_person = @person, phone_number = @phone WHERE organization_code = @id";
                    break;
                case 2:
                    queryModify = "DELETE FROM Organization WHERE organization_code = @id";
                    break;
            }

            command = new SQLiteCommand(queryModify, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@title", title);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@person", person);
            command.Parameters.AddWithValue("@phone", phone);

            command.ExecuteNonQuery();
        }

        // Функция для обновления таблицы Прохождение практики
        public void UpdateInternShip(string id, string org, string assessment, string report, string status, string notes)
        {
            string queryModify = "UPDATE Internship SET organization_code = @org, assessment = @assessment, report = @report, internship_status = @status, note = @notes WHERE internship_code = @id";

            command = new SQLiteCommand(queryModify, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@org", org);
            command.Parameters.AddWithValue("@assessment", assessment);
            command.Parameters.AddWithValue("@report", report);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@notes", notes);

            command.ExecuteNonQuery();
        }

        // Отсортированные студенты
        public DataTable Students(string condition = "")
        {
            // Образование виртуальной таблицы
            buferTable = new DataTable();
            string orderCustomersQuery = $"SELECT FIO FROM Student {condition} ORDER BY FIO ";

            dataAdapter = new SQLiteDataAdapter(orderCustomersQuery, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Отсортированные Организации, с которыми есть договор
        public DataTable OrganizationWithContract()
        {
            // Образование виртуальной таблицы
            buferTable = new DataTable();
            string orderCustomersQuery = "SELECT O.organization_code AS Код, O.title FROM Organization O INNER JOIN Contract C ON O.organization_code = C.organization_code WHERE DATE('now') BETWEEN DATE(C.start_date) AND DATE(C.end_date) ORDER BY O.title";

            dataAdapter = new SQLiteDataAdapter(orderCustomersQuery, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Select Группы
        public DataTable SelectGroup()
        {
            // Образование виртуальной таблицы
            buferTable = new DataTable();
            string groupQuery = "SELECT Shifr_gr AS Группа FROM 'Group'";

            dataAdapter = new SQLiteDataAdapter(groupQuery, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Добавить практику
        public void addPractice(string teacher, string subject, string dStart, string dEnd)
        {
            string queryModify = @"INSERT INTO Practice (subject_code, start_date, end_date, teacher) VALUES (@subject, @dStart, @dEnd, @teacher)";

            command = new SQLiteCommand(queryModify, connection);

            command.Parameters.AddWithValue("@teacher", teacher);
            command.Parameters.AddWithValue("@subject", subject);
            command.Parameters.AddWithValue("@dStart", dStart);
            command.Parameters.AddWithValue("@dEnd", dEnd);

            command.ExecuteNonQuery();
        }

        // Добавить ведомость
        public void addInternship(string practice, string group)
        {
            string queryModify = "INSERT INTO Internship (practice_code, student_code) SELECT @practice, Nom_stud FROM Student WHERE Shifr_gr = @group";

            command = new SQLiteCommand(queryModify, connection);

            command.Parameters.AddWithValue("@practice", practice);
            command.Parameters.AddWithValue("@group", group);

            command.ExecuteNonQuery();
        }
    }
}
