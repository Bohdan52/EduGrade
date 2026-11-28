package org.example;

import java.awt.Desktop;
import java.io.File;
import java.io.FileWriter;
import java.io.IOException;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.ResultSet;
import java.sql.Statement;

public class ReportGenerator {

    public static void main(String[] args) {
        // Рядок підключення до БД №2 (використовуємо Windows Authentication)
        // Використовуйте порт, який ви побачили в IPAll
        String connectionUrl = "jdbc:sqlserver://localhost:1433;databaseName=EduGrade_DB2;user=sa;password=Student123;encrypt=true;trustServerCertificate=true;";
        // Назва файлу, який ми створимо
        String fileName = "GradeReport.html";

        try (Connection connection = DriverManager.getConnection(connectionUrl);
             Statement statement = connection.createStatement();
             FileWriter writer = new FileWriter(fileName)) {

            System.out.println("Підключення до БД №2 успішне! Генерація звіту...");

            // Починаємо формувати HTML-сторінку
            writer.write("<html><head><meta charset='UTF-8'>");
            writer.write("<style>table {border-collapse: collapse; width: 50%; margin: 20px auto;} th, td {border: 1px solid black; padding: 8px; text-align: left;} th {background-color: #f2f2f2;}</style>");
            writer.write("<title>Звіт успішності</title></head><body>");

            writer.write("<h2 style='text-align:center;'>Звіт: Успішність студентів</h2>");
            writer.write("<table>");
            writer.write("<tr><th>ID</th><th>ПІБ</th><th>Група</th><th>Середній бал</th></tr>");

            // Виконуємо SQL-запит до БД №2
            String sql = "SELECT StudentId, FullName, GroupName, AverageGrade FROM Report_StudentPerformance";
            ResultSet rs = statement.executeQuery(sql);

            // Проходимося по кожному рядку з бази і додаємо його в таблицю
            while (rs.next()) {
                int id = rs.getInt("StudentId");
                String name = rs.getString("FullName");
                String group = rs.getString("GroupName");
                double avgGrade = rs.getDouble("AverageGrade");

                writer.write("<tr>");
                writer.write("<td>" + id + "</td>");
                writer.write("<td>" + name + "</td>");
                writer.write("<td>" + group + "</td>");
                writer.write("<td>" + avgGrade + "</td>");
                writer.write("</tr>");
            }

            // Закриваємо HTML-теги
            writer.write("</table></body></html>");

            System.out.println("Звіт успішно згенеровано у файлі " + fileName);

        } catch (Exception e) {
            System.out.println("Помилка: " + e.getMessage());
            e.printStackTrace();
        }

        // Відкриваємо згенерований файл у браузері за замовчуванням
        try {
            File htmlFile = new File(fileName);
            if (htmlFile.exists()) {
                Desktop.getDesktop().browse(htmlFile.toURI());
            }
        } catch (IOException e) {
            System.out.println("Не вдалося відкрити браузер автоматично.");
        }
    }
}