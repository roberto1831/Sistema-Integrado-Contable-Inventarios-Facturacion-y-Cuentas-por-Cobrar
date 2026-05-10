# 🏢 Sistema Integrado Empresarial – Contabilidad, Inventarios, Facturación y CxC

![.NET](https://img.shields.io/badge/.NET_8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Vue.js](https://img.shields.io/badge/Vue_3-4FC08D?style=for-the-badge&logo=vuedotjs&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Entity Framework](https://img.shields.io/badge/EF_Core_9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-Real--Time-FF6B6B?style=for-the-badge)
![JWT](https://img.shields.io/badge/JWT-OAuth2-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)

> Sistema empresarial completo para gestión de procesos contables, financieros y administrativos, con backend **ASP.NET Core 8**, frontend **Vue 3** y comunicación en tiempo real via **SignalR**.

---

## 🏗️ Arquitectura del Sistema

```
┌─────────────────────────────────────┐
│         Frontend – Vue 3 + Vite     │
│     Vue Router · Componentes        │
└──────────────────┬──────────────────┘
                   │ REST API + SignalR
┌──────────────────▼──────────────────┐
│       Backend – ASP.NET Core 8      │
│   EF Core 9 · JWT · Google OAuth    │
│         Swagger · SignalR           │
└──────────────────┬──────────────────┘
                   │
┌──────────────────▼──────────────────┐
│            SQL Server               │
│       Base de datos principal       │
└─────────────────────────────────────┘
```

---

## 🧩 Módulos del Sistema

| Módulo | Funcionalidad |
|---|---|
| 📦 **Inventarios** | Control de stock, entradas y salidas de productos |
| 🧾 **Facturación** | Emisión y gestión de facturas |
| 💰 **Cuentas por Cobrar** | Seguimiento de deudas y pagos pendientes |
| 📊 **Contabilidad** | Registro de movimientos contables |
| 👥 **Usuarios y Autenticación** | JWT + Google OAuth, control de roles |
| 💬 **Chat en Tiempo Real** | Mensajería interna via SignalR |

---

## 🛠️ Tecnologías Utilizadas

### Backend
| Tecnología | Uso |
|---|---|
| ASP.NET Core 8 | Framework principal |
| Entity Framework Core 9 | ORM y migraciones |
| SQL Server | Base de datos relacional |
| JWT + Google OAuth | Autenticación y autorización |
| SignalR | Comunicación en tiempo real |
| Swagger | Documentación de API |

### Frontend
| Tecnología | Uso |
|---|---|
| Vue 3 + Vite | Framework UI y bundler |
| Vue Router | Navegación entre módulos |
| Componentes Modulares | Arquitectura escalable |

---

## ⚙️ Configuración y Ejecución

### Prerrequisitos
- .NET 8 SDK
- Node.js 18+
- SQL Server

### Backend

```bash
cd Backend
dotnet restore
dotnet run
```

> 📄 Swagger UI disponible en: **http://localhost:5000/swagger**

### Frontend

```bash
cd frontend
npm install
npm run dev
```

> 🌐 Aplicación disponible en: **http://localhost:5173**

### Configuración de Base de Datos

```bash
# Aplicar migraciones
cd Backend
dotnet ef database update
```

---

## 🔐 Autenticación

El sistema soporta dos métodos de autenticación:

- **JWT** — login tradicional con usuario y contraseña
- **Google OAuth** — inicio de sesión con cuenta Google

---

## 👤 Autor

**Ing. Roberto Toapanta**  
Ingeniero en Tecnologías de la Información  
📍 Quito, Ecuador  
🔗 [GitHub](https://github.com/roberto1831) · [LinkedIn](https://linkedin.com/in/roberto1831)

---

## 📄 Licencia

Uso académico / demostrativo. No apto para producción sin revisión de seguridad.
