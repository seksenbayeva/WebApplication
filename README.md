# WebApplication (Учебный проект ASP.NET Core MVC)

## 📌 Описание
Проект создан в рамках выполнения **1-й аттестации**.  
Основная цель — освоение шаблона **MVC (Model-View-Controller)** в ASP.NET Core и перенос веб-шаблона из Webflow в структуру MVC-приложения.

---

## ✅ Что сделано:
1. **Создан проект ASP.NET Core MVC** в Visual Studio.  
2. **Добавлены модели (Models):**
   - `Agency` — основная информация о компании.  
   - `ServiceItem` — описание услуг.  
   - `Project` — проекты компании.  
   - `PricingPlan` — тарифные планы.  
   - Интерфейсы (`IAgencyService`, `IServiceCatalog`, `IProjectRepository`).  
3. **Реализованы сервисы (Infrastructure):**
   - `AgencyService` — возвращает данные о компании и услугах.  
   - `InMemoryProjectRepository` — тестовое хранилище проектов.  
   - `InMemoryServiceCatalog` — тестовое хранилище услуг.  
4. **Добавлен контроллер** `HomeController` для связи моделей и представлений.  
5. **Созданы представления (Views):**
   - `Index.cshtml` — главная страница, вывод данных о компании, услугах и проектах.  
   - Использован HTML-шаблон из Webflow, подключены изображения.  
6. Настроена структура папок `wwwroot` (css, js, images).  
7. Исправлены ошибки компиляции (добавлены свойства в модели, корректные методы в сервисах).  
8. Проверен вывод информации на страницу (название компании, описание, количество услуг и проектов).  

---

## 📂 Структура проекта
- **Controllers/**
  - `HomeController.cs`
- **Models/**
  - **Abstractions/**
    - `IAgencyService.cs`  
    - `IServiceCatalog.cs`  
    - `IProjectRepository.cs`  
  - **Domain/**
    - `Agency.cs`  
    - `ServiceItem.cs`  
    - `Project.cs`  
    - `PricingPlan.cs`  
  - **Infrastructure/**
    - `AgencyService.cs`  
    - `InMemoryServiceCatalog.cs`  
    - `InMemoryProjectRepository.cs`  
- **Views/**
  - **Home/**
    - `Index.cshtml`  
    - `Privacy.cshtml`  
  - **Shared/**
    - `_Layout.cshtml`  
    - `_ViewImports.cshtml`  
    - `_ViewStart.cshtml`  

---


## Анжелина
Выполнено: 29.09.2025
