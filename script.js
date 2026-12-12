// Speedy Sushi leaderboard
// Replace the Firebase values below with the same configuration used by your app.

import { initializeApp } from "https://www.gstatic.com/firebasejs/13.4.0/firebase-app.js";
import { getDatabase, ref, onValue } from "https://www.gstatic.com/firebasejs/13.4.0/firebase-database.js";

const firebaseConfig = {
  apiKey: "AIzaSyAsRqzoYtFKUrZ7bW8daT-_tnCGz4LFrOY",
  authDomain: "speedy-sushi-ar.firebaseapp.com",
  databaseURL: "https://speedy-sushi-ar-default-rtdb.asia-southeast1.firebasedatabase.app",
  projectId: "speedy-sushi-ar",
  storageBucket: "speedy-sushi-ar.firebasestorage.app",
  messagingSenderId: "122047594619",
  appId: "1:047594619:web:94f737da55c0ca827322de"
};

const app = initializeApp(firebaseConfig);
const db = getDatabase(app);
const usersRef = ref(db, "users");

const boardBody = document.getElementById("leaderboard-body");
const categorySelect = document.getElementById("category-select");

const categories = {
  highScore: { title: "HIGH SCORE", heading: "STAGE / HP LEFT", sort: (a, b) =>
    number(b, "gameLevel") - number(a, "gameLevel") ||
    number(b, "healthRemaining") - number(a, "healthRemaining") },
  level: { title: "PLAYER LEVEL", heading: "LEVEL", sort: (a, b) => number(b, "level") - number(a, "level") },
  gamesWon: { title: "GAMES WON", heading: "WINS", sort: (a, b) => number(b, "gamesWon") - number(a, "gamesWon") },
  gamesPlayed: { title: "GAMES PLAYED", heading: "GAMES", sort: (a, b) => number(b, "gamesPlayed") - number(a, "gamesPlayed") },
  gamesLost: { title: "GAMES LOST", heading: "LOSSES", sort: (a, b) => number(b, "gamesLost") - number(a, "gamesLost") },
  totalMerges: { title: "UNITS MERGED", heading: "MERGED", sort: (a, b) => number(b, "totalMerges") - number(a, "totalMerges") },
  totalSpawnedUnits: { title: "UNITS SPAWNED", heading: "SPAWNED", sort: (a, b) => number(b, "totalSpawnedUnits") - number(a, "totalSpawnedUnits") },
  totalMoneyEarned: { title: "MONEY EARNED", heading: "EARNED", sort: (a, b) => number(b, "totalMoneyEarned") - number(a, "totalMoneyEarned") },
  totalMoneySpent: { title: "MONEY SPENT", heading: "SPENT", sort: (a, b) => number(b, "totalMoneySpent") - number(a, "totalMoneySpent") }
};

let players = [];

function number(player, key) {
  // Missing optional statistics are treated as zero.
  const value = Number(player[key]);
  return Number.isFinite(value) ? value : 0;
}

function formatNumber(value) {
  return new Intl.NumberFormat().format(value);
}

function formatDate(value) {
  if (value === undefined || value === null || value === "") return "—";
  let date;
  if (typeof value === "number") {
    // Supports Unix timestamps in seconds or milliseconds.
    date = new Date(value < 1e12 ? value * 1000 : value);
  } else {
    date = new Date(value);
  }
  if (Number.isNaN(date.getTime())) return String(value);
  return date.toLocaleDateString(undefined, { day: "numeric", month: "short", year: "numeric" });
}

function getScore(player, category) {
  if (category === "highScore") {
    return `<span class="score-value">STAGE ${formatNumber(number(player, "gameLevel"))}</span>
      <span class="score-detail">${formatNumber(number(player, "healthRemaining"))} HP</span>`;
  }
  const key = category;
  return `<span class="score-value">${formatNumber(number(player, key))}</span>`;
}

function renderLeaderboard() {
  const category = categorySelect.value;
  const config = categories[category];
  const ranked = [...players].sort(config.sort);

  document.getElementById("board-title").textContent = config.title;
  document.getElementById("score-heading").textContent = config.heading;
  document.getElementById("player-total").textContent = `${ranked.length} PLAYERS`;

  if (!ranked.length) {
    boardBody.innerHTML = '<tr><td colspan="4" class="message-cell">No player data found yet.</td></tr>';
    return;
  }

  boardBody.replaceChildren();
  ranked.forEach((player, index) => {
    const row = document.createElement("tr");

    const rankCell = document.createElement("td");
    const rank = document.createElement("span");
    rank.className = `rank${index < 3 ? " top" : ""}`;
    rank.textContent = `#${index + 1}`;
    rankCell.append(rank);

    const playerCell = document.createElement("td");
    const playerWrap = document.createElement("div");
    playerWrap.className = "player-cell";
    const avatar = document.createElement("span");
    avatar.className = "avatar";
    avatar.textContent = (String(player.username || "P").trim().charAt(0) || "P").toUpperCase();
    const name = document.createElement("span");
    name.className = "player-name";
    name.textContent = player.username || "Unknown player";
    playerWrap.append(avatar, name);
    playerCell.append(playerWrap);

    const scoreCell = document.createElement("td");
    scoreCell.className = "score-col";
    // Score markup is generated only from numeric values, not database-provided HTML.
    scoreCell.innerHTML = getScore(player, category);

    const dateCell = document.createElement("td");
    dateCell.className = "date-value";
    dateCell.textContent = formatDate(player.accountCreationDate);

    row.append(rankCell, playerCell, scoreCell, dateCell);
    boardBody.append(row);
  });
}

categorySelect.addEventListener("change", renderLeaderboard);

onValue(usersRef, (snapshot) => {
  players = [];
  if (snapshot.exists()) {
    snapshot.forEach((userSnapshot) => {
      const data = userSnapshot.val() || {};
      players.push({
        ...data,
        // Keep the Firebase Authentication UID available if you later want profile links.
        uid: userSnapshot.key
      });
    });
  }

  document.getElementById("player-count").textContent = formatNumber(players.length);
  document.getElementById("games-count").textContent = formatNumber(
    players.reduce((sum, player) => sum + number(player, "gamesPlayed"), 0)
  );
  document.getElementById("wins-count").textContent = formatNumber(
    players.reduce((sum, player) => sum + number(player, "gamesWon"), 0)
  );
  document.getElementById("updated-at").textContent = new Date().toLocaleTimeString([], {
    hour: "2-digit", minute: "2-digit"
  });
  document.getElementById("connection-status").textContent = "CONNECTED";
  renderLeaderboard();
}, (error) => {
  console.error("Firebase leaderboard error:", error);
  document.getElementById("connection-status").textContent = "CONNECTION ERROR";
  boardBody.innerHTML = '<tr><td colspan="4" class="message-cell">Could not load the leaderboard. Check your Firebase database rules and configuration.</td></tr>';
});
