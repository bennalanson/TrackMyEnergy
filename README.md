# ⚡ TrackMyEnergy

**TrackMyEnergy** is an interactive, bilingual (**English / Bahasa Indonesia**) electrical appliance energy and cost estimator built around Indonesian **PLN (Perusahaan Listrik Negara)** electricity tariff tiers. It helps households, students, and small businesses audit daily kWh usage, estimate monthly electricity bills, and pinpoint high-consumption appliances.

🔗 **Live Web App:** [https://bennalanson.github.io/TrackMyEnergy/](https://bennalanson.github.io/TrackMyEnergy/)

---

## ✨ What You Can Do

* **Calculate Real-Time Energy & Costs:** Enter appliance quantity, wattage, and daily usage hours to automatically compute daily consumption (`kWh`), daily cost (`Rp`), 30-day monthly estimates, and percentage contribution per device.
* **Select Official PLN Tariff Tiers:** Switch between subsidized and non-subsidized residential/business classes (`R-1/TR 450 VA` up to `R-2/R-3 6,600+ VA` and `B-1/TR`) or enter a custom `Rp/kWh` rate.
* **Use Built-In Presets or Custom Appliances:** Pick from 35+ pre-loaded household and office appliances with typical average wattage suggestions, or type your own custom devices (automatically saved to your browser).
* **Visualize Cost Drivers:** View a live color-coded energy share breakdown bar that highlights which appliance contributes the most to your electricity bill.
* **Switch Languages Seamlessly:** Toggle between **EN** and **ID** at any time—UI labels, tariff descriptions, and appliance names translate dynamically.
* **Export Audit Reports:** Download your calculation summary as a styled Excel workbook (`.xlsx`), plain spreadsheet (`.csv`), print-ready audit report (`PDF`), or raw data backup (`.json`).
* **Auto-Save Locally:** Your appliance list and tariff settings persist automatically in `localStorage` across browser reloads.

---

## 🛠️ Tech Stack

* **Web Application:** ASP.NET Core MVC (C# / Razor Views)
* **Frontend & Static Live Demo:** HTML5, CSS3, Bootstrap 5, Vanilla JavaScript, HTML5 Canvas
* **Spreadsheet Export:** [SheetJS (`xlsx-js-style`)](https://github.com/gitbrent/xlsx-js-style)

---

## 🚀 Running Locally

### Option 1: Static Web Version (No Setup Required)
Open `index.html` directly in any modern web browser, or visit the [live GitHub Pages deployment](https://bennalanson.github.io/TrackMyEnergy/).

### Option 2: ASP.NET Core MVC Project
1. Clone the repository:
   ```bash
   git clone [https://github.com/bennalanson/TrackMyEnergy.git](https://github.com/bennalanson/TrackMyEnergy.git)
