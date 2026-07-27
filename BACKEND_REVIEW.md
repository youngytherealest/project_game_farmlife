# Backend Review - FarmLife.Api

## 1. Tong quan

Backend hien tai la mot ASP.NET Core Web API cho game nong trai, nam tai:

```text
server/FarmLife.Api
```

Project dang giu dung huong dan ban dau:

- Khong dung Repository Pattern.
- Controller chi nhan request va tra response.
- Nghiep vu nam trong Service.
- Entity va class dung tieng Anh.
- Du lieu hien thi cho nguoi choi co the dung tieng Viet.
- Cau truc don gian, de doc, de mo rong.

## 2. Cau truc backend hien tai

```text
server/FarmLife.Api/
├── Controllers/
│   └── PlayerController.cs
├── Data/
│   └── GameDbContext.cs
├── Dtos/
│   ├── InventoryItemDto.cs
│   └── PlayerProfileDto.cs
├── Models/
│   ├── ItemDefinition.cs
│   ├── PlayerInventoryItem.cs
│   └── PlayerProfile.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   ├── IPlayerService.cs
│   └── PlayerService.cs
├── Program.cs
├── FarmLife.Api.csproj
├── FarmLife.Api.http
├── appsettings.json
└── appsettings.Development.json
```

Ghi chu:

- `bin/` va `obj/` la thu muc build/generated cua .NET, khong tinh la source chinh.
- Template `WeatherForecastController.cs` va `WeatherForecast.cs` da duoc xoa de backend khong con module mau khong lien quan.

## 3. Entity / Model

### PlayerProfile

File:

```text
server/FarmLife.Api/Models/PlayerProfile.cs
```

Muc dich:

- Luu thong tin co ban cua nguoi choi.

Fields:

| Field | Type | Y nghia |
|---|---|---|
| Id | Guid | Khoa chinh nguoi choi |
| DisplayName | string | Ten hien thi cua nguoi choi |
| Level | int | Cap do |
| Exp | int | Kinh nghiem |
| Coins | int | So xu |
| Energy | int | Nang luong |

### ItemDefinition

File:

```text
server/FarmLife.Api/Models/ItemDefinition.cs
```

Muc dich:

- Dinh nghia item trong game.
- Day la du lieu goc cua item, vi du hat giong, nong san.

Fields:

| Field | Type | Y nghia |
|---|---|---|
| Id | Guid | Khoa chinh item definition |
| Code | string | Ma item dung trong he thong |
| Name | string | Ten hien thi cho nguoi choi |
| ItemType | string | Loai item |
| Rarity | string | Do hiem |
| SellPrice | int | Gia ban |
| Stackable | bool | Co the cong don hay khong |

### PlayerInventoryItem

File:

```text
server/FarmLife.Api/Models/PlayerInventoryItem.cs
```

Muc dich:

- Luu so luong item ma nguoi choi dang co.

Fields:

| Field | Type | Y nghia |
|---|---|---|
| Id | Guid | Khoa chinh inventory item |
| PlayerProfileId | Guid | Id nguoi choi |
| ItemCode | string | Ma item, lien ket logic voi ItemDefinition.Code |
| Quantity | int | So luong item |

## 4. DTO

### PlayerProfileDto

File:

```text
server/FarmLife.Api/Dtos/PlayerProfileDto.cs
```

Muc dich:

- Response tra ve cho Unity khi lay thong tin nguoi choi.

Fields:

| Field | Type |
|---|---|
| Id | Guid |
| DisplayName | string |
| Level | int |
| Exp | int |
| Coins | int |
| Energy | int |
| InventoryItems | List<InventoryItemDto> |

### InventoryItemDto

File:

```text
server/FarmLife.Api/Dtos/InventoryItemDto.cs
```

Muc dich:

- Response item trong tui do cua nguoi choi, da gom thong tin tu inventory va item definition.

Fields:

| Field | Type |
|---|---|
| ItemCode | string |
| ItemName | string |
| ItemType | string |
| Rarity | string |
| SellPrice | int |
| Quantity | int |

## 5. DbContext

File:

```text
server/FarmLife.Api/Data/GameDbContext.cs
```

Class:

```text
GameDbContext : DbContext
```

DbSet hien co:

| DbSet | Entity |
|---|---|
| PlayerProfiles | PlayerProfile |
| ItemDefinitions | ItemDefinition |
| PlayerInventoryItems | PlayerInventoryItem |

Seed data hien co:

### Player

| Field | Value |
|---|---|
| Id | 11111111-1111-1111-1111-111111111111 |
| DisplayName | Nông Dân Thử Nghiệm |
| Level | 1 |
| Exp | 0 |
| Coins | 500 |
| Energy | 30 |

### Item definitions

| Code | Name | ItemType | Rarity | SellPrice | Stackable |
|---|---|---|---|---:|---|
| carrot_seed | Hạt cà rốt | Hạt giống | Thường | 1 | true |
| carrot_crop | Cà rốt | Nông sản | Thường | 5 | true |
| fire_seed | Hạt lửa | Hạt chiến đấu | Hiếm | 20 | true |

### Player inventory

| PlayerProfileId | ItemCode | Quantity |
|---|---|---:|
| 11111111-1111-1111-1111-111111111111 | carrot_seed | 5 |
| 11111111-1111-1111-1111-111111111111 | carrot_crop | 0 |
| 11111111-1111-1111-1111-111111111111 | fire_seed | 1 |

Ghi chu:

- Seed dang duoc khai bao bang `HasData` trong `OnModelCreating`.
- Hien chua co thu muc `Migrations/` trong source.

## 6. Service

### IPlayerService

File:

```text
server/FarmLife.Api/Services/IPlayerService.cs
```

Method:

```text
Task<PlayerProfileDto?> GetPlayerProfileAsync(Guid playerId)
```

Muc dich:

- Khai bao contract lay profile nguoi choi.

### PlayerService

File:

```text
server/FarmLife.Api/Services/PlayerService.cs
```

Muc dich:

- Chua nghiep vu lay thong tin nguoi choi.
- Query `PlayerProfiles`.
- Query `PlayerInventoryItems`.
- Join voi `ItemDefinitions` bang `ItemCode` va `Code`.
- Map du lieu sang `PlayerProfileDto`.

Luồng xử lý chính:

1. Tim player theo `playerId`.
2. Neu khong co player, tra ve `null`.
3. Lay inventory cua player.
4. Join inventory voi item definition.
5. Tra ve DTO gom profile va danh sach item.

## 7. Controller

### PlayerController

File:

```text
server/FarmLife.Api/Controllers/PlayerController.cs
```

Route goc:

```http
api/player
```

Dependency:

```text
IPlayerService
```

Controller hien chi:

- Nhan request.
- Goi service.
- Tra response `200 OK` hoac `404 Not Found`.

Khong chua logic nghiep vu.

## 8. API route

### Get player profile

```http
GET /api/player/{playerId}
```

Vi du voi seed player:

```http
GET /api/player/11111111-1111-1111-1111-111111111111
```

Response thanh cong:

```http
200 OK
```

Body dang `PlayerProfileDto`:

```json
{
  "id": "11111111-1111-1111-1111-111111111111",
  "displayName": "Nông Dân Thử Nghiệm",
  "level": 1,
  "exp": 0,
  "coins": 500,
  "energy": 30,
  "inventoryItems": [
    {
      "itemCode": "carrot_crop",
      "itemName": "Cà rốt",
      "itemType": "Nông sản",
      "rarity": "Thường",
      "sellPrice": 5,
      "quantity": 0
    }
  ]
}
```

Neu khong tim thay player:

```http
404 Not Found
```

## 9. Program.cs configuration

File:

```text
server/FarmLife.Api/Program.cs
```

Dang ky service:

```text
AddScoped<IPlayerService, PlayerService>()
```

Dang ky DbContext:

```text
AddDbContext<GameDbContext>()
UseNpgsql(...)
```

Swagger:

```text
AddEndpointsApiExplorer()
AddSwaggerGen()
UseSwagger()
UseSwaggerUI()
```

CORS:

```text
Policy name: UnityClient
AllowAnyOrigin()
AllowAnyHeader()
AllowAnyMethod()
```

HTTPS redirect:

```text
UseHttpsRedirection() dang duoc comment de Unity local goi API de hon.
```

## 10. Database / PostgreSQL

Connection string development:

File:

```text
server/FarmLife.Api/appsettings.Development.json
```

Value:

```text
Host=localhost;Port=5432;Database=farmlife_db;Username=farmlife_user;Password=farmlife_password
```

Docker PostgreSQL:

File:

```text
docker-compose.yml
```

Thong tin:

| Key | Value |
|---|---|
| Container | farmlife_postgres |
| Image | postgres:latest |
| Database | farmlife_db |
| User | farmlife_user |
| Password | farmlife_password |
| Port | 5432:5432 |

DBeaver co the ket noi bang thong tin tren.

## 11. Package da cai

File:

```text
server/FarmLife.Api/FarmLife.Api.csproj
```

Target framework:

```text
net10.0
```

Packages:

| Package | Version | Muc dich |
|---|---:|---|
| Microsoft.AspNetCore.OpenApi | 10.0.10 | Ho tro OpenAPI |
| Microsoft.EntityFrameworkCore.Design | 10.0.10 | EF Core design-time tools |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.3 | PostgreSQL provider cho EF Core |
| Swashbuckle.AspNetCore | 10.2.3 | Swagger UI / Swagger generator |

Project settings:

| Setting | Value |
|---|---|
| Nullable | enable |
| ImplicitUsings | enable |

## 12. File da duoc tao / sua / xoa

### Da tao

```text
server/FarmLife.Api/Controllers/PlayerController.cs
server/FarmLife.Api/Dtos/InventoryItemDto.cs
server/FarmLife.Api/Dtos/PlayerProfileDto.cs
server/FarmLife.Api/Services/IPlayerService.cs
server/FarmLife.Api/Services/PlayerService.cs
BACKEND_REVIEW.md
```

### Da sua

```text
server/FarmLife.Api/Program.cs
server/FarmLife.Api/appsettings.Development.json
```

### Da co san va dang duoc su dung

```text
server/FarmLife.Api/Data/GameDbContext.cs
server/FarmLife.Api/Models/ItemDefinition.cs
server/FarmLife.Api/Models/PlayerInventoryItem.cs
server/FarmLife.Api/Models/PlayerProfile.cs
server/FarmLife.Api/FarmLife.Api.csproj
server/FarmLife.Api/appsettings.json
server/FarmLife.Api/FarmLife.Api.http
docker-compose.yml
```

### Da xoa

```text
server/FarmLife.Api/Controllers/WeatherForecastController.cs
server/FarmLife.Api/WeatherForecast.cs
```

## 13. Trang thai build gan nhat

Lenh da chay:

```bash
dotnet build
```

Ket qua:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```

## 14. Ghi chu hien tai

- Backend hien co moi phuc vu viec lay player profile va inventory.
- Chua co API tao player, cap nhat inventory, farming, shop, crop growth, energy regen.
- Chua co Repository Pattern theo dung yeu cau ban dau.
- Chua co EF migration trong source. Seed da khai bao trong `GameDbContext`, nhung de ghi vao PostgreSQL can chay theo flow migration/database update hoac mot buoc khoi tao database rieng khi duoc yeu cau.
