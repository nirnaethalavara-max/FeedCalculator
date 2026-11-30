# FeedCalculator 🐄

[🇬🇧 English](#english) | [🇧🇾 Беларуская](#беларуская)

---

<a name="english"></a>
## 🇬🇧 English

A **Blazor WebAssembly** web calculator for fast and convenient calculation of cattle herd feed unit requirements.

### 🔗 Live Demo
The application is available online:  
👉 **[Open FeedCalculator](https://nirnaethalavara-max.github.io/FeedCalculator/)

### ✨ Features
- **Instant Calculation:** The total updates automatically in real time as you type, without page reloads.
- **Flexible Period:** Calculate requirements for a single day or any custom number of days with automatic Belarusian pluralization (*дзень / дні / дзён*).
- **Herd Group Breakdown** (based on a 400 kg average cow weight):
  - Calves (0–8 months)
  - Calves (9–15 months)
  - Dry and pregnant (up to 6 months) cows
  - Pregnant (7–9 months) cows
  - Bulls
- **Input Validation:** Protects against invalid characters and out-of-range numbers, plus a one-click reset button.
- **Responsive Design:** Clean, mobile-friendly interface built with Bootstrap.

### 🛠 Tech Stack
- **C# / .NET**
- **Blazor WebAssembly**
- **Bootstrap 5**
- **GitHub Pages / GitHub Actions** (CI/CD deployment)

### 🚀 Running Locally
1. Clone the repository:
   ```bash
   git clone https://github.com/nirnaethalavara-max?tab=repositories
   ```
2. Open `FeedCalculatorSol.slnx` in **Visual Studio** (or run `dotnet run` in the project directory).
3. Ensure `<base href="/" />` is set in `wwwroot/index.html` for local development.

---

<a name="беларуская"></a>
## 🇧🇾 Беларуская

Вэб-калькулятар на **Blazor WebAssembly** для хуткага і зручнага разліку патрэбы статку буйной рагатай жывёлы ў кармавых адзінках.

### 🔗 Дэма-версія
Праграма даступная анлайн па спасылцы:  
👉 **[Адкрыць FeedCalculator](https://nirnaethalavara-max.github.io/FeedCalculator/)

### ✨ Магчымасці
- **Імгненны разлік:** вынік абнаўляецца аўтаматычна адразу падчас уводу лічбаў без перазагрузкі старонкі.
- **Гнуткі перыяд:** разлік патрэбы на 1 дзень або на любую зададзеную колькасць дзён з аўтаматычным скланеннем слова (*дзень / дні / дзён*).
- **Улік розных груп жывёл** (з разліку сярэдняй жывой масы каровы 400 кг):
  - Цяляты (0–8 мес.)
  - Цяляты (9–15 мес.)
  - Ялавыя і сцельныя (да 6 мес.) каровы
  - Сцельныя (7–9 мес.) каровы
  - Быкі
- **Абарона ад памылак:** валідацыя ўводу, блакіроўка некарэктных сімвалаў і кнопка хуткай ачысткі ўсіх палёў.
- **Адаптыўны дызайн:** зручны інтэрфейс як для камп'ютара, так і для мабільнага тэлефона.

### 🛠 Тэхналогіі
- **C# / .NET**
- **Blazor WebAssembly**
- **Bootstrap 5**
- **GitHub Pages / GitHub Actions** (аўтаматычная зборка і дэплой)

### 🚀 Як запусціць лакальна
1. Кланіруйце рэпазіторый:
   ```bash
   git clone https://github.com/nirnaethalavara-max?tab=repositories
   ```
2. Адкрыйце рашэнне `FeedCalculatorSol.slnx` у **Visual Studio** (або запусціце праз камандны радок `dotnet run` у папцы праекта).
3. Для лакальнага запуску ў файле `wwwroot/index.html` павінен быць указаны шлях `<base href="/" />`.
