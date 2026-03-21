# Audio-Philosophie — Admin Panel

The admin area (`/Admin/`) provides full content management for the Audio-Philosophie catalog.

## Access

| URL | Description |
|-----|-------------|
| `/Admin/Users/LogOn` | Login page |
| `/Admin/Home/Dashboard` | Dashboard (after login) |
| `/Admin/Users/LogOff` | Logout |

**Session timeout:** 30 minutes (HttpOnly cookie).

All admin routes are protected by the `[Authenticate]` attribute. Unauthenticated requests are redirected to `/Admin/Users/LogOn`.

---

## Sections

### Users — `/Admin/Users/`

Manage admin accounts.

| Route | Description |
|-------|-------------|
| `GET  /Admin/Users/List` | Paginated user list |
| `GET  /Admin/Users/Add` | Create new user |
| `GET  /Admin/Users/Edit?id=X` | Change user password |
| `GET  /Admin/Users/Views?id=X` | View user details |

---

### Categories — `/Admin/Category/`

Manage product categories. Each category has:
- Multi-language name and HTML description (DE / RU / UK)
- A cover image (uploaded via form)
- Visibility flag (`IsShowCategory`)

| Route | Description |
|-------|-------------|
| `GET  /Admin/Category/List` | Paginated category list |
| `GET  /Admin/Category/Add` | Create category + upload image |
| `POST /Admin/Category/Add` | Save new category |
| `GET  /Admin/Category/Edit?id=X` | Edit category + replace image |
| `POST /Admin/Category/Edit` | Update category |
| `GET  /Admin/Category/DeleteAll?id=X` | **Cascade delete** (category + all items + photos) |

> ⚠️ `DeleteAll` permanently removes the category and all its associated products and images.

---

### Articles (Products) — `/Admin/Articles/`

Manage products within a category. Each product supports:
- Multiple photos (one marked as main)
- Multiple feature specifications (selected from a shared pool)
- Multi-language description

| Route | Description |
|-------|-------------|
| `GET  /Admin/Articles/List?id=X` | Products in a category |
| `GET  /Admin/Articles/Add?id=X` | New product form |
| `POST /Admin/Articles/Add` | Save product + photos + features |
| `GET  /Admin/Articles/Edit?id=X` | Edit product details |
| `GET  /Admin/Articles/EditPhotos?id=X` | Manage product photos |
| `POST /Admin/Articles/EditPhotos` | Update photos |
| `GET  /Admin/Articles/EditFeatures?id=X` | Manage product features |
| `POST /Admin/Articles/EditFeatures` | Update features |
| `GET  /Admin/Articles/Views?id=X` | Preview product |
| `GET  /Admin/Articles/Delete?id=X` | Delete product |

---

### HTML Content — `/Admin/Html/`

Editable HTML blocks rendered on the public site by code name (e.g. `losung_html_code`, `story_html_code`, `contact_html_code`).

| Route | Description |
|-------|-------------|
| `GET  /Admin/Html/List` | All HTML blocks |
| `GET  /Admin/Html/Add` | Create new block |
| `POST /Admin/Html/Add` | Save block |
| `GET  /Admin/Html/Edit?id=X` | Edit block content |
| `POST /Admin/Html/Edit` | Update block |
| `GET  /Admin/Html/Delete?id=X` | Delete block |
| `GET  /Admin/Html/Views?id=X` | Preview block |

---

### File Manager — `/Admin/FileManager/`

Browse, upload, and delete static files on the server.

| Route | Description |
|-------|-------------|
| `GET  /Admin/FileManager/List?partialTypeEnum=Directory` | Browse directories |
| `GET  /Admin/FileManager/List?partialTypeEnum=Files&path=X` | Files in directory |
| `GET  /Admin/FileManager/AddDirectory` | Create directory form |
| `POST /Admin/FileManager/AddDirectory` | Create directory |
| `GET  /Admin/FileManager/AddFiles?directory=X` | File upload form |
| `POST /Admin/FileManager/AddFiles` | Upload files |
| `GET  /Admin/FileManager/Delete?name=X&partialTypeEnum=Y` | Delete file or directory |
| `GET  /Admin/FileManager/Views?path=X` | View file details |

Files are stored under `Content/Uploads/`. On Linux (Docker), path casing is **case-sensitive**.

---

### Social Buttons — `/Admin/SocialButtons/`

Manage social media link buttons displayed on the public site. Each button has a name, raw HTML snippet, display order, and active status.

| Route | Description |
|-------|-------------|
| `GET  /Admin/SocialButtons/List` | All buttons |
| `GET  /Admin/SocialButtons/Add` | Create button |
| `POST /Admin/SocialButtons/Add` | Save button |
| `GET  /Admin/SocialButtons/Edit?id=X` | Edit button |
| `POST /Admin/SocialButtons/Edit` | Update button |
| `GET  /Admin/SocialButtons/Delete?id=X` | Delete button |

---

### Home Service Buttons — `/Admin/HomeServiceButtons/`

Manage the service/feature buttons shown on the home page.

| Route | Description |
|-------|-------------|
| `GET  /Admin/HomeServiceButtons/List` | All buttons |
| `GET  /Admin/HomeServiceButtons/Add` | Create button (with image upload) |
| `GET  /Admin/HomeServiceButtons/Edit?id=X` | Edit button |

---

## Upload Paths

| Content type | Physical path |
|--------------|--------------|
| Product images | `Content/Uploads/Sites/images/items/booster/` |
| Category images | `Content/Uploads/Sites/images/categories/` |

## Utilities

| Class | Location | Purpose |
|-------|----------|---------|
| `WebConfig` | `Controllers/Utils/WebConfig.cs` | Reads `AppSettings` from config |
| `FileTransfer` | `Controllers/Utils/FileTransfer.cs` | File upload / delete / directory ops |
| `FileManagerHelper` | `Controllers/Helper/FileManagerHelper.cs` | Builds image URL and physical paths |
| `CryptographyHelper` | `Controllers/Helper/CryptographyHelper.cs` | Password hashing |
| `LocalizationHelper` | `Controllers/Helper/LocalizationHelper.cs` | Language/culture resolution |
