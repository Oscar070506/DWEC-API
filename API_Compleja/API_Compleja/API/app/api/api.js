const http = require("http");
const fs = require("fs");
const path = require("path");
const moviePath = path.join(__dirname, "movies.json");
const movieData = JSON.parse(fs.readFileSync(moviePath, "utf8"));

const server = http.createServer((req, res) => {
    res.setHeader("Content-Type", "application/json");

    if (req.url === "/movies") {
        res.write(JSON.stringify(movieData));
        res.end();
    } else {
        res.write(JSON.stringify({ error: "Endpoint no encontrado" }));
        res.end();
    }
});

server.listen(3000, () => {
    console.log("API de Películas lista en http://localhost:3000/movies");
});
