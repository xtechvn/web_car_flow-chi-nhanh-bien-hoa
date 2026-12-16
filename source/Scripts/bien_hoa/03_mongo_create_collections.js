/**
 * Biên Hòa — tạo Mongo collections trong database CarLog
 * (theo mẫu Data_Car_Binh_Duong / VehicleActivityLog_Binh_Duong)
 *
 * Chạy bằng mongosh:
 *   mongosh "mongodb://adavigoroot:adavigo%402022@103.163.216.60:27017/CarLog?authSource=admin" 03_mongo_create_collections.js
 *
 * Hoặc trong MongoDB Compass → mongosh tab, paste nội dung dưới.
 */
const dbName = "CarLog";
const collections = ["Data_Car_Bien_Hoa", "VehicleActivityLog_Bien_Hoa"];

db = db.getSiblingDB(dbName);

for (const name of collections) {
  const exists = db.getCollectionNames().includes(name);
  if (exists) {
    print(`SKIP (already exists): ${dbName}.${name}`);
  } else {
    db.createCollection(name);
    print(`CREATED: ${dbName}.${name}`);
  }
}

print("Collections in CarLog:");
printjson(db.getCollectionNames().filter((n) => n.includes("Bien_Hoa") || n.includes("Binh_Duong")));
