package org.example;

import java.awt.Desktop;
import java.nio.file.Path;
import java.sql.Connection;
import java.sql.DriverManager;
import java.util.ArrayList;
import java.util.List;

public class Main {

    public static void main(String[] args) {
        boolean open = true;
        String which = null;
        for (String arg : args) {
            if (arg.equals("--no-open")) open = false;
            else which = arg;
        }

        List<ReportGenerator.Report> selected = select(which);
        if (selected == null) {
            printUsage();
            System.exit(1);
        }

        try {
            Config config = Config.load();
            List<Path> files = new ArrayList<>();

            try (Connection connection = DriverManager.getConnection(config.url, config.user, config.password)) {
                System.out.println("Підключення до БД №2 успішне.");
                for (var report : selected) {
                    Path file = ReportGenerator.generate(connection, report, Path.of("output"));
                    files.add(file);
                    System.out.println("Звіт " + report.number() + " збережено: " + file.toAbsolutePath());
                }
            }

            if (open) {
                openInBrowser(files);
            }
        } catch (Exception e) {
            System.err.println("Помилка: " + e.getMessage());
            System.exit(2);
        }
    }

    private static List<ReportGenerator.Report> select(String which) {
        if (which == null) return null;
        if (which.equalsIgnoreCase("all")) return ReportGenerator.REPORTS;
        try {
            int number = Integer.parseInt(which);
            List<ReportGenerator.Report> found = ReportGenerator.REPORTS.stream()
                    .filter(r -> r.number() == number).toList();
            return found.isEmpty() ? null : found;
        } catch (NumberFormatException e) {
            return null;
        }
    }

    private static void openInBrowser(List<Path> files) {
        if (!Desktop.isDesktopSupported() || !Desktop.getDesktop().isSupported(Desktop.Action.BROWSE)) {
            System.out.println("Автоматичне відкриття браузера недоступне, відкрийте файли вручну.");
            return;
        }
        for (Path file : files) {
            try {
                Desktop.getDesktop().browse(file.toUri());
            } catch (Exception e) {
                System.out.println("Не вдалося відкрити " + file + ": " + e.getMessage());
            }
        }
    }

    private static void printUsage() {
        System.out.println("Використання: java -jar EduGradeReports.jar <1|2|3|all> [--no-open]");
        System.out.println("  1 - Успішність студентів");
        System.out.println("  2 - Статистика за дисциплінами");
        System.out.println("  3 - Рейтинг студентів за середнім балом");
    }
}