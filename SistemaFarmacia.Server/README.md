# Sistema Farmacia - Solución Completa

## Descripción
Sistema web completo de gestión farmacéutica desarrollado con ASP.NET Web API (Backend) y HTML/CSS/JavaScript (Frontend). Incluye autenticación JWT, sistema de roles, CRUD completo con Stored Procedures, reportes avanzados y diseño moderno con modo claro/oscuro.

## Estructura del Proyecto

```
SistemaFarmacia/
├── SistemaFarmacia.Server/          # API Backend (ASP.NET Web API)
│   ├── Controllers/                 # Controladores API
│   │   ├── AuthController.cs
│   │   ├── UsuariosController.cs
│   │   └── ReportesController.cs
│   ├── Data/                        # Capa de datos
│   │   ├── DatabaseContext.cs
│   │   └── ScriptsSQL/              # Stored Procedures
│   │       ├── sp_Usuario.sql
│   │       ├── sp_Producto.sql
│   │       └── sp_Reportes.sql
│   ├── DTOs/                        # Objetos de transferencia
│   │   └── ModelsDTO.cs
│   ├── Services/                    # Servicios de negocio
│   │   ├── AuthService.cs
│   │   ├── UsuarioService.cs
│   │   └── ReportesService.cs
│   └── Web.config                   # Configuración
└── SistemaFarmacia.Admin/           # Frontend Admin
    ├── login.html                   # Pantalla de login
    ├── dashboard.html               # Dashboard principal
    ├── css/
    │   ├── login.css
    │   └── dashboard.css
    └── js/
        ├── login.js
        └── dashboard.js
```

## Características Principales

### Backend (API)
- ✅ **ASP.NET Web API 5.2.7** con .NET Framework 4.7.2
- ✅ **Autenticación JWT** con sistema de roles
- ✅ **Arquitectura de capas** (Controllers, Services, Data)
- ✅ **Stored Procedures** para todos los CRUD
- ✅ **Conexión SQL Server** con autenticación Windows
- ✅ **DTOs** para transferencia de datos
- ✅ **8 Reportes** incluyendo uno con 5+ INNER JOIN

### Frontend (Admin)
- ✅ **Diseño moderno** con paleta pastel (rositas, violetas, lilas)
- ✅ **Modo claro y oscuro** con transiciones suaves
- ✅ **Dashboard responsivo** con tarjetas y gráficas
- ✅ **Login 50/50** (imagen izquierda, formulario derecha)
- ✅ **Menú lateral** con navegación intuitiva
- ✅ **Gráficas interactivas** con Chart.js
- ✅ **Tablas CRUD** con acciones inline
- ✅ **Notificaciones** toast modernas

## Requisitos del Sistema

### Servidor
- **Servidor**: LAPTOP-D6I27TDG
- **Base de datos**: SistemaFarmacia (35 tablas, 10 relaciones M:N)
- **Conexión**: Autenticación Windows (Integrated Security=True)
- **Framework**: ASP.NET Framework 4.7.2
- **IDE**: Visual Studio 2019

### Dependencias
- Microsoft.AspNet.WebApi 5.2.7
- System.IdentityModel.Tokens.Jwt 6.15.1
- Microsoft.IdentityModel.Tokens 6.15.1
- Newtonsoft.Json 12.0.2
- Chart.js (CDN)

## Instalación y Configuración

### 1. Configurar Base de Datos
```sql
-- Ejecutar los scripts SQL en orden:
-- 1. sp_Usuario.sql
-- 2. sp_Producto.sql  
-- 3. sp_Reportes.sql
```

### 2. Configurar Conexión
El archivo `Web.config` ya está configurado con:
```xml
<connectionStrings>
  <add name="FarmaciaDB"
       connectionString="Data Source=LAPTOP-D6I27TDG;Initial Catalog=SistemaFarmacia;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Instalar Paquetes NuGet
```bash
# En Visual Studio Package Manager Console:
Install-Package System.IdentityModel.Tokens.Jwt -Version 6.15.1
Install-Package Microsoft.IdentityModel.Tokens -Version 6.15.1
Install-Package System.Configuration.ConfigurationManager -Version 6.0.0
```

### 4. Ejecutar Proyecto
1. Abrir `SistemaFarmacia.Server.sln` en Visual Studio 2019
2. Compilar la solución (Ctrl+Shift+B)
3. Ejecutar el proyecto (F5)
4. La API estará disponible en: `https://localhost:44370/api`

### 5. Abrir Frontend
1. Abrir `SistemaFarmacia.Admin/login.html` en navegador
2. Usar credenciales de prueba o crear usuario desde API

## API Endpoints

### Autenticación
- `POST /api/auth/login` - Iniciar sesión
- `POST /api/auth/validate` - Validar token

### Usuarios
- `GET /api/usuarios` - Listar usuarios
- `GET /api/usuarios/{id}` - Obtener usuario
- `POST /api/usuarios` - Crear usuario
- `PUT /api/usuarios/{id}` - Actualizar usuario
- `DELETE /api/usuarios/{id}` - Eliminar usuario

### Reportes
- `GET /api/reportes/dashboard-stats` - Estadísticas dashboard
- `GET /api/reportes/ventas-por-mes` - Ventas por mes
- `GET /api/reportes/productos-mas-vendidos` - Productos más vendidos
- `GET /api/reportes/clientes-frecuentes` - Clientes frecuentes

## Roles y Permisos

### Administrador
- ✅ CRUD completo de todas las tablas
- ✅ Acceso a todos los reportes
- ✅ Gestión de usuarios y roles
- ✅ Configuración del sistema

### Empleado
- ✅ CRUD limitado según permisos
- ✅ Acceso a reportes básicos
- ✅ Gestión de pedidos y productos

### Cliente
- 🔄 E-commerce (próximamente)
- 🔄 Carrito de compras
- 🔄 Gestión de direcciones
- 🔄 Sistema de pagos

## Reportes Implementados

1. **Ventas por Mes** - Gráfico de líneas con tendencias
2. **Productos Más Vendidos** - Top 10 productos
3. **Clientes Frecuentes** - Top 10 clientes por compras
4. **Pedidos por Estado** - Distribución de estados
5. **Ingresos vs Gastos** - Comparativa financiera
6. **Promociones Activas** - Promociones vigentes
7. **Stock Bajo Mínimo** - Alertas de inventario
8. **Reporte Consolidado** - Con 5+ INNER JOIN

## Características de Diseño

### Paleta de Colores
- **Primario**: #E8B4F0 (Rosa pastel)
- **Secundario**: #B8E6F0 (Azul claro)
- **Acento**: #F0B8E8 (Lila suave)
- **Degradados**: Suaves y modernos

### Modo Oscuro
- **Primario**: #8B5A9F (Morado oscuro)
- **Secundario**: #5A8B9F (Azul oscuro)
- **Acento**: #9F5A8B (Rosa oscuro)

### Componentes
- **Tarjetas**: Bordes redondeados, sombras suaves
- **Botones**: Degradados, efectos hover
- **Formularios**: Inputs modernos con iconos
- **Tablas**: Responsivas con acciones inline
- **Gráficas**: Chart.js con colores pastel

## Funcionalidades Implementadas

### ✅ Completado
- [x] Autenticación JWT completa
- [x] Sistema de roles funcional
- [x] CRUD de usuarios con SPs
- [x] Dashboard con estadísticas
- [x] Gráficas interactivas
- [x] Modo claro/oscuro
- [x] Diseño responsivo
- [x] Notificaciones toast
- [x] 8 reportes básicos
- [x] Reporte consolidado con JOINs

### 🔄 En Desarrollo
- [ ] CRUD completo de productos
- [ ] CRUD completo de pedidos
- [ ] Módulo de inventario
- [ ] Sistema de pagos
- [ ] E-commerce frontend

### 📋 Próximas Funcionalidades
- [ ] Exportación de reportes (PDF, Excel)
- [ ] Notificaciones push
- [ ] Chat en tiempo real
- [ ] App móvil
- [ ] Integración con APIs externas

## Troubleshooting

### Error de Conexión a BD
```bash
# Verificar que SQL Server esté ejecutándose
# Verificar autenticación Windows
# Verificar que la base de datos SistemaFarmacia existe
```

### Error de CORS
```csharp
// En WebApiConfig.cs agregar:
config.EnableCors();
```

### Error de JWT
```bash
# Verificar que el token no haya expirado
# Verificar configuración en Web.config
# Verificar que el usuario tenga rol válido
```

## Contribución

1. Fork el proyecto
2. Crear rama feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit cambios (`git commit -am 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Crear Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT. Ver `LICENSE` para más detalles.

## Contacto

- **Desarrollado por**: Katherine Trujillo & Daniela Carrillo
- **Proyecto**: Sistema de Base de Datos
- **Año**: 2024

---

## Notas de Desarrollo

### Arquitectura
- **Patrón**: Arquitectura de capas
- **Separación**: API y Frontend completamente separados
- **Escalabilidad**: Preparado para microservicios

### Seguridad
- **JWT**: Tokens con expiración configurable
- **Roles**: Sistema granular de permisos
- **Validación**: DTOs con Data Annotations
- **Sanitización**: Parámetros SQL parametrizados

### Performance
- **Conexiones**: Pool de conexiones SQL
- **Caché**: Preparado para implementar Redis
- **Compresión**: Gzip habilitado
- **CDN**: Recursos estáticos optimizados
