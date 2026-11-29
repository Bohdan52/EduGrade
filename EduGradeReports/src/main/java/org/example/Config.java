package org.example;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Properties;

final class Config {
    final String url;
    final String user;
    final String password;

    private Config(String url, String user, String password) {
        this.url = url;
        this.user = user;
        this.password = password;
    }

    static Config load() throws IOException {
        Properties props = new Properties();
        Path file = Path.of("config.properties");
        if (Files.exists(file)) {
            try (var reader = Files.newBufferedReader(file, StandardCharsets.UTF_8)) {
                props.load(reader);
            }
        }

        String url = pick("EDUGRADE_DB_URL", props, "db.url");
        String user = pick("EDUGRADE_DB_USER", props, "db.user");
        String password = pick("EDUGRADE_DB_PASSWORD", props, "db.password");

        if (url == null || user == null || password == null) {
            throw new IllegalStateException(
                    "Не задано параметри підключення. Створіть файл config.properties "
                            + "(зразок: config.properties.example) або змінні середовища "
                            + "EDUGRADE_DB_URL, EDUGRADE_DB_USER, EDUGRADE_DB_PASSWORD.");
        }
        return new Config(url, user, password);
    }

    private static String pick(String envName, Properties props, String propName) {
        String value = System.getenv(envName);
        if (value == null || value.isBlank()) {
            value = props.getProperty(propName);
        }
        return (value == null || value.isBlank()) ? null : value.trim();
    }
}