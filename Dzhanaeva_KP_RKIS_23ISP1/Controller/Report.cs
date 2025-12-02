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
    class Report
    {
        SQLiteConnection connection;
        SQLiteCommand command;
        SQLiteDataAdapter dataAdapter;
        DataTable buferTable;

        // Конструктор для открытия соединения
        public Report(string conn)
        {
            connection = new SQLiteConnection(conn);
            connection.Open();
        }

        // Организации-партнёры
        public DataTable Partner()
        {
            buferTable = new DataTable();
            string query = @"SELECT O.title AS Организация, Count(I.student_code) AS Количество_студентов, Round(avg(I.assessment), 2) AS Средняя_оценка_практики
FROM Organization O INNER JOIN Internship I ON I.organization_code = O.organization_code
WHERE assessment IS NOT NULL AND assessment <> 0
GROUP BY Организация";

            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Организации без контракта
        public DataTable WithoutContract()
        {
            buferTable = new DataTable();
            string query = @"SELECT O.title AS Организация, O.address AS Адрес, O.contact_person AS Контактное_лицо, O.phone_number AS Телефон
FROM Organization O LEFT JOIN Contract C ON C.organization_code = O.organization_code
WHERE C.organization_code IS NULL";

            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Ответственные
        public DataTable ResponsibleTeachers()
        {
            buferTable = new DataTable();
            string query = @"SELECT T.FIO AS Фамилия, COUNT(P.practice_code) AS Количество_практик, T.Nom_tel AS Телефон
FROM Teacher T LEFT JOIN Practice P ON P.teacher = T.Tab_nom
WHERE P.practice_code IS NOT NULL
GROUP BY Фамилия";

            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Проваленные практики
        public DataTable FailedPractices()
        {
            buferTable = new DataTable();
            string query = @"SELECT S.FIO AS Студент, S.code AS Предмет, P.start_date AS Дата_начала, P.end_date AS Дата_конца, I.note AS Замечание
FROM Internship I INNER JOIN Student S ON I.student_code = S.Nom_stud INNER JOIN Practice P ON P.practice_code = I.practice_code INNER JOIN subjects_in_cycle S ON S.id = P.subject_code
WHERE I.internship_status = 'Не пройден'";

            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }

        // Успеваемость группы
        public DataTable GroupPerformance()
        {
            buferTable = new DataTable();
            string query = @"SELECT S.Shifr_gr AS Группа, S.code AS Практика, Round(avg(I.assessment), 2) AS Средняя_успеваемость
FROM Student S INNER JOIN Internship I ON S.Nom_stud = I.student_code INNER JOIN Practice P ON P.practice_code = I.practice_code INNER JOIN subjects_in_cycle S ON S.id = P.subject_code
WHERE I.assessment IS NOT NULL AND I.assessment <> 0
GROUP BY S.Shifr_gr, S.code";

            dataAdapter = new SQLiteDataAdapter(query, connection);
            dataAdapter.Fill(buferTable);

            return buferTable;
        }
    }
}
