# Microservices E-Commerce (.NET 8 + Ocelot)

Plateforme e-commerce construite selon une **architecture microservices** en ASP.NET Core 8, avec une **API Gateway Ocelot** unifiant 7 services indépendants. Chaque service possède sa propre base de données (pattern *database per service*), son authentification JWT et sa documentation Swagger, agrégée au niveau de la passerelle.

> Projet réalisé dans un but d'apprentissage des architectures distribuées : découpage en services, communication via API Gateway, sécurité par jetons JWT et persistance isolée par domaine.

## Architecture

```mermaid
flowchart TB
    Client([Client Web / Mobile])
    Client -->|HTTP :5000| GW

    subgraph GW_ZONE[API Gateway]
        GW["EC_GateWay - Ocelot<br/>:5000<br/>Swagger unifie"]
    end

    GW -->|/auth| AUTH["EC_Auth_Service<br/>:5006"]
    GW -->|/utilisateurs| USER["EC_User_Service<br/>:5002"]
    GW -->|/produits| PROD["EC_Product_Service<br/>:5001"]
    GW -->|/panier| CART["EC_Cart_Service<br/>:5004"]
    GW -->|/commandes| ORDER["EC_Order_Service<br/>:5003"]
    GW -->|/paiement| PAY["EC_Payment_Service<br/>:5005"]

    AUTH --- AUTHDB[("auth_db")]
    USER --- USERDB[("users_db")]
    PROD --- PRODDB[("products_db")]
    CART --- CARTDB[("cart_db")]
    ORDER --- ORDERDB[("orders_db")]
    PAY -.->|API| STRIPE{{"Stripe"}}
```

## Services

| Service | Port | Route via Gateway | Base de données | Rôle |
|---|---|---|---|---|
| **EC_GateWay** (Ocelot) | 5000 | — | — | Point d'entrée unique, routage, Swagger agrégé |
| **EC_Auth_Service** | 5006 | `/auth` | `auth_db` | Inscription, connexion, émission des jetons JWT |
| **EC_User_Service** | 5002 | `/utilisateurs` | `users_db` | Gestion des profils utilisateurs |
| **EC_Product_Service** | 5001 | `/produits` | `products_db` | Catalogue produits |
| **EC_Cart_Service** | 5004 | `/panier` | `cart_db` | Panier d'achat |
| **EC_Order_Service** | 5003 | `/commandes` | `orders_db` | Commandes |
| **EC_Payment_Service** | 5005 | `/paiement` | — (Stripe) | Paiement via Stripe |

## Stack technique

- **.NET 8** / ASP.NET Core Web API
- **Ocelot 24** + **MMLib.SwaggerForOcelot** (API Gateway + Swagger unifié)
- **Entity Framework Core 8** (SQL Server / LocalDB), migrations par service
- **JWT** (`Microsoft.AspNetCore.Authentication.JwtBearer`) pour l'authentification
- **ASP.NET Core Identity** (service d'authentification)
- **Stripe** (service de paiement)
- **Swashbuckle / Swagger** pour la documentation d'API

## Prérequis

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server LocalDB** (fourni avec Visual Studio, ou via le SQL Server Express LocalDB installer)
- Outil EF Core : `dotnet tool install --global dotnet-ef`

## Configuration des secrets

⚠️ **Aucun secret n'est versionné.** Les fichiers `appsettings.json` et `appsettings.Development.json` sont ignorés par Git. Chaque service fournit un modèle `appsettings.json.example`.

Pour chaque service, copiez le modèle puis renseignez vos valeurs :

```bash
# Exemple pour le service d'authentification
cp EC_Auth_Service/appsettings.json.example EC_Auth_Service/appsettings.json
```

### Clé JWT

Les services qui valident les jetons (`Auth`, `Cart`, `Order`, `Product`, `User`) lisent la clé de signature depuis la configuration (`Jwt:Key`). Le système de configuration .NET fusionne automatiquement, par ordre de priorité croissante : `appsettings.json` → **User Secrets** → **variables d'environnement**.

**Méthode recommandée — User Secrets (.NET)** — la clé n'est jamais écrite dans le dossier du projet :

```bash
cd EC_Auth_Service
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "VOTRE_CLE_JWT_MIN_32_CARACTERES"
```

**Alternative — variable d'environnement** (le `:` devient `__`) :

```bash
# PowerShell
$env:Jwt__Key = "VOTRE_CLE_JWT_MIN_32_CARACTERES"
```

> La clé JWT doit être **identique** sur tous les services qui la valident, et faire **au moins 32 caractères**.

### Clé Stripe

Le service de paiement lit `Stripe:SecretKey` (voir `EC_Payment_Service/appsettings.json.example`). Fournissez votre clé de test Stripe via User Secrets ou variable d'environnement `Stripe__SecretKey`.

## Lancement

Chaque service se lance indépendamment. Ouvrez un terminal par service (ou utilisez plusieurs profils de lancement) :

```bash
# 1. Appliquer les migrations (services avec base de données)
dotnet ef database update --project EC_Auth_Service
dotnet ef database update --project EC_User_Service
dotnet ef database update --project EC_Product_Service
dotnet ef database update --project EC_Cart_Service
dotnet ef database update --project EC_Order_Service

# 2. Démarrer les services (un terminal chacun)
dotnet run --project EC_Product_Service   # :5001
dotnet run --project EC_User_Service      # :5002
dotnet run --project EC_Order_Service     # :5003
dotnet run --project EC_Cart_Service      # :5004
dotnet run --project EC_Payment_Service   # :5005
dotnet run --project EC_Auth_Service      # :5006

# 3. Démarrer la passerelle en dernier
dotnet run --project EC_GateWay           # :5000
```

Une fois tous les services démarrés, la passerelle est accessible sur **http://localhost:5000** et le Swagger unifié sur **http://localhost:5000/swagger**.

## Structure du dépôt

```
microservices-ecommerce/
├── EC_MicroServives.sln
├── EC_GateWay/            # API Gateway Ocelot (+ routes/*.json)
├── EC_Auth_Service/       # Authentification + JWT
├── EC_User_Service/       # Utilisateurs
├── EC_Product_Service/    # Produits
├── EC_Cart_Service/       # Panier
├── EC_Order_Service/      # Commandes
└── EC_Payment_Service/    # Paiement (Stripe)
```

## Licence

Distribué sous licence MIT. Voir [LICENSE](LICENSE).
