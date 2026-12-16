/* ===== פיצ'ר: "האם אלון מגיע אליי?" =====
   בסיס נתונים – טבלת ServiceAreas (area_id, city_name, is_served).
   באב־טיפוס הטבלה מדומה כמערך. במערכת האמיתית הרשימה נשלפת מהשרת
   בשאילתה אחת:  SELECT city_name, is_served FROM ServiceAreas;
   (רשימת הערים היא נתוני דוגמה – יש לאמת מול אלון)            */
const ServiceAreas = [
  { area_id: 1, city_name: "קריית אונו",  is_served: true  },
  { area_id: 2, city_name: "גני תקווה",   is_served: true  },
  { area_id: 3, city_name: "סביון",       is_served: true  },
  { area_id: 4, city_name: "יהוד",        is_served: true  },
  { area_id: 5, city_name: "אור יהודה",   is_served: true  },
  { area_id: 6, city_name: "פתח תקווה",   is_served: true  },
  { area_id: 7, city_name: "גבעת שמואל",  is_served: true  },
  { area_id: 8, city_name: "רמת גן",      is_served: true  },
  { area_id: 9, city_name: "חיפה",        is_served: false }
];

/* שליפת הנתונים בטעינת העמוד (מדמה קריאה לשרת) */
function loadServiceAreas() {
  return Promise.resolve(ServiceAreas);
}

let cities = [];
loadServiceAreas().then(list => {
  cities = list;
  document.getElementById("cityList").innerHTML =
    list.map(r => `<option value="${r.city_name}">`).join("");
});

/* נרמול טקסט: מתעלם מרווחים, מקפים, גרשיים ו"קרית"/"קריית" */
function normalize(s) {
  return s.trim()
    .replace(/קרית/g, "קריית")
    .replace(/["'״׳\-\s]/g, "");
}

/* בדיקה בצד הלקוח והצגת תוצאה */
function checkArea() {
  const input = document.getElementById("cityInput").value;
  const box = document.getElementById("areaResult");

  if (!input.trim()) {
    box.className = "area-result empty";
    box.innerHTML = "נא להקליד שם עיר 🙂";
    return;
  }

  const found = cities.find(r => normalize(r.city_name) === normalize(input));
  const servedList = cities.filter(r => r.is_served).map(r => r.city_name).join(", ");

  if (found && found.is_served) {
    box.className = "area-result yes";
    box.innerHTML = `
      <div class="big">✅ אלון מגיע אליך ל${found.city_name}!</div>
      <div>אפשר ליצור קשר עכשיו:</div>
      <div class="buttons">
        <a class="about-btn btn-call" href="tel:0532845121">📞 התקשרו</a>
        <a class="about-btn btn-wa" href="https://wa.me/972532845121">💬 וואטסאפ</a>
      </div>`;
  } else if (found && !found.is_served) {
    box.className = "area-result no";
    box.innerHTML = `
      <div class="big">❌ אלון לא מגיע ל${found.city_name}</div>
      <div>אזורי השירות: ${servedList}</div>`;
  } else {
    box.className = "area-result no";
    box.innerHTML = `
      <div class="big">😕 כרגע אין שירות באזור שלך</div>
      <div>אזורי השירות: ${servedList}</div>`;
  }
}
