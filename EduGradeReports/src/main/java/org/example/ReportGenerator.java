package org.example;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.sql.Connection;
import java.sql.ResultSet;
import java.sql.ResultSetMetaData;
import java.sql.SQLException;
import java.sql.Statement;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;


final class ReportGenerator {

    record Report(int number, String title, String sql, List<String> headers) {}

    static final List<Report> REPORTS = List.of(
            new Report(1, "Відомість успішності за дисциплінами",
                    "SELECT PeriodName, GroupName, SubjectName, TeacherName, StudentName, "
                            + "GradesCount, AverageGrade "
                            + "FROM Report_Gradebook "
                            + "ORDER BY PeriodName, GroupName, SubjectName, StudentName",
                    List.of("Семестр", "Група", "Дисципліна", "Викладач", "Студент",
                            "Кількість оцінок", "Середній бал")),

            new Report(2, "Відвідуваність студентів за семестр",
                    "SELECT PeriodName, GroupName, StudentName, TotalLessons, PresentLessons, "
                            + "CASE WHEN TotalLessons = 0 THEN NULL "
                            + "ELSE CAST(100.0 * PresentLessons / TotalLessons AS DECIMAL(5,2)) END "
                            + "FROM Report_Attendance "
                            + "ORDER BY PeriodName, GroupName, StudentName",
                    List.of("Семестр", "Група", "Студент", "Занять", "Був присутній", "Відвідуваність, %")),

            new Report(3, "Рейтинг студентів групи за середнім балом",
                    "SELECT ROW_NUMBER() OVER (PARTITION BY GroupName ORDER BY AverageGrade DESC, FullName) AS Place, "
                            + "GroupName, FullName, AverageGrade "
                            + "FROM Report_StudentPerformance WHERE AverageGrade IS NOT NULL "
                            + "ORDER BY GroupName, Place",
                    List.of("Місце", "Група", "ПІБ", "Середній бал"))
    );


    static String format(Object value) {
        if (value == null) return "—";
        if (value instanceof BigDecimal d) return d.setScale(2, RoundingMode.HALF_UP).toPlainString();
        return value.toString();
    }

    static Path generate(Connection connection, Report report, Path outputDir)
            throws SQLException, java.io.IOException {

        StringBuilder html = new StringBuilder();
        html.append("<!DOCTYPE html><html lang='uk'><head><meta charset='UTF-8'>")
                .append("<title>").append(escape(report.title())).append("</title>")
                .append("<style>")
                .append("body{font-family:Segoe UI,Arial,sans-serif;margin:30px;}")
                .append("h2{text-align:center;margin-bottom:4px;}")
                .append(".meta{text-align:center;color:#666;margin-bottom:20px;}")
                .append("table{border-collapse:collapse;width:70%;margin:0 auto;}")
                .append("th,td{border:1px solid #444;padding:8px;text-align:left;}")
                .append("th{background:#f2f2f2;}")
                .append("td.num{text-align:right;}")
                .append("@media print{button{display:none;}}")
                .append("</style></head><body>")
                .append("<h2>Звіт ").append(report.number()).append(": ")
                .append(escape(report.title())).append("</h2>")
                .append("<div class='meta'>Сформовано: ")
                .append(LocalDateTime.now().format(DateTimeFormatter.ofPattern("dd.MM.yyyy HH:mm")))
                .append(" &nbsp; <button onclick='window.print()'>Друк</button></div>")
                .append("<table><tr>");

        for (String header : report.headers()) {
            html.append("<th>").append(escape(header)).append("</th>");
        }
        html.append("</tr>");

        int rows = 0;
        try (Statement statement = connection.createStatement();
             ResultSet rs = statement.executeQuery(report.sql())) {

            ResultSetMetaData meta = rs.getMetaData();
            int columns = meta.getColumnCount();

            while (rs.next()) {
                html.append("<tr>");
                for (int i = 1; i <= columns; i++) {
                    Object value = rs.getObject(i);
                    boolean numeric = value instanceof Number;
                    html.append(numeric ? "<td class='num'>" : "<td>")
                            .append(escape(format(value)))
                            .append("</td>");
                }
                html.append("</tr>");
                rows++;
            }
        }

        if (rows == 0) {
            html.append("<tr><td colspan='").append(report.headers().size())
                    .append("' style='text-align:center;color:#888'>Немає даних</td></tr>");
        }
        html.append("</table></body></html>");

        Files.createDirectories(outputDir);
        Path file = outputDir.resolve("report_" + report.number() + ".html");
        Files.writeString(file, html.toString(), StandardCharsets.UTF_8);
        return file;
    }

    static String escape(String text) {
        return text.replace("&", "&amp;")
                .replace("<", "&lt;")
                .replace(">", "&gt;")
                .replace("\"", "&quot;")
                .replace("'", "&#39;");
    }
}