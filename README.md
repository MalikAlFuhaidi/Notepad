# 📝 Notepad — C# Windows Forms

> A classic-style desktop text editor built with C# and Windows Forms (.NET Framework 4.8). Featuring a menu-driven interface, RichTextBox editor, keyboard shortcuts, text alignment, writing orientation, and a collection of application icons and resources.

---

## 🚀 Project Overview

Notepad is a desktop text editor inspired by the classic Windows Notepad application.

The project is being developed as a practical C# and Windows Forms exercise, with a focus on building a desktop application from the ground up, organizing its interface, and implementing its functionality step by step.

The current development focuses on the main application window and its menu system, providing the foundation for the upcoming editing and file-management operations.

---

## 🏗️ Application Structure

```text
Notepad
│
├── Form1
│   ├── MenuStrip
│   │   ├── File
│   │   │   ├── New
│   │   │   ├── Save
│   │   │   ├── Save As
│   │   │   ├── New Window
│   │   │   └── Exit
│   │   │
│   │   ├── Edit
│   │   │   ├── Undo / Redo
│   │   │   ├── Cut / Copy / Paste / Delete
│   │   │   ├── Select All
│   │   │   └── Date & Time
│   │   │
│   │   ├── Format
│   │   │   ├── Text Alignment
│   │   │   └── Writing Orientation
│   │   │
│   │   ├── View
│   │   ├── Tools
│   │   └── Help
│   │
│   └── rtbEditor
│       └── RichTextBox
│
├── Properties
│   ├── Resources.resx
│   └── Resources.Designer.cs
│
└── Resources
    └── Application Icons & Images
```

---

## ⚙️ Main Interface Components

| Component | Purpose |
|---|---|
| **Form** | Main application window |
| **MenuStrip** | Main menu navigation |
| **ToolStripMenuItem** | Menu commands and actions |
| **RichTextBox** | Main text editing area |
| **Keyboard Shortcuts** | Quick access to common commands |
| **Application Resources** | Icons and images used by the interface |

---

## 🧩 Menu System

| Menu | Available Commands |
|---|---|
| **File** | New, Save, Save As, New Window, Exit |
| **Edit** | Undo, Redo, Cut, Copy, Paste, Delete, Select All, Date & Time |
| **Format** | Text Alignment, Writing Orientation |
| **View** | View-related menu |
| **Tools** | Tools-related menu |
| **Help** | Help-related menu |

---

## 🎯 Implemented Interface Features

- Main Notepad application window.
- Menu bar organized into six main sections.
- RichTextBox as the primary editing area.
- Keyboard shortcuts assigned to common editing commands.
- Text alignment options:
  - Left
  - Center
  - Right
- Writing orientation options:
  - Left-to-Right (LTR)
  - Right-to-Left (RTL)
- Application icons and image resources.
- WinForms event-handler connections for menu commands.

---

## 🔧 Development Approach

The project is developed incrementally, separating interface development from application logic as much as the Windows Forms architecture allows.

The development workflow uses Git branches to track the different stages of implementation.

### Development Phases

| Phase | Description | Status |
|---|---|---|
| **UI** | Main window, menus, editor, icons, and interface layout | ✅ Completed |
| **Logic** | Implementing and testing application operations | ⏳ Planned |
| **Integration** | Integrating completed development branches | ⏳ Planned |

---

## 🛠️ Tech Stack

| | |
|---|---|
| **Language** | C# |
| **Framework** | .NET Framework 4.8 |
| **UI Technology** | Windows Forms (WinForms) |
| **IDE** | Visual Studio 2022 |
| **Application Type** | Desktop Application |
| **Version Control** | Git |
| **Remote Repository** | GitHub |

---

## 🌿 Git Workflow

The project follows a branch-based development workflow:

```text
main
  │
  └── develop
        │
        ├── feature/notepad-ui
        │
        └── feature/notepad-logic
```

- **main:** Stable project version.
- **develop:** Integration branch.
- **feature/notepad-ui:** Main application interface.
- **feature/notepad-logic:** Application functionality and operations.

---

## 📦 Getting Started

### Prerequisites

- Windows
- Visual Studio 2022
- .NET Framework 4.8 Developer Pack

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/MalikAlFuhaidi/Notepad.git
   ```

2. Open `Notepad.sln` in Visual Studio 2022.
3. Build the solution.
4. Run the application.

---

## 📊 Project Status

**Current Status: In Development**

The main interface has been implemented and committed. The next development stage focuses on completing and testing the editor's functionality.

---

## 👨‍💻 Author

**Malik Al-Fuhaidi**

- GitHub: [MalikAlFuhaidi](https://github.com/MalikAlFuhaidi)

---

## 🙏 Acknowledgment

This project is part of my practical learning journey in C# and Windows Forms development through the Programming Advices learning roadmap.

**[Programming Advices](https://programmingadvices.com)**

---

## 🔜 What's Next?

- Complete file operations.
- Implement and test text-editing commands.
- Improve application behavior.
- Complete the Logic phase.
- Integrate the development branches and prepare a stable release.
