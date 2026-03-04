# Drawing Application - User Manual

## Table of Contents
1. [Getting Started](#getting-started)
2. [Drawing Tools](#drawing-tools)
3. [File Operations](#file-operations)
4. [Keyboard Shortcuts](#keyboard-shortcuts)
5. [Advanced Features](#advanced-features)
6. [Settings & Preferences](#settings--preferences)
7. [Troubleshooting](#troubleshooting)

---

## Getting Started

### First Launch
When you first launch the Drawing Application, you'll see:
- A modern Ribbon interface at the top
- An empty canvas area in the center
- A status bar at the bottom showing cursor position, zoom level, and current tool

### Creating Your First Drawing
1. Click **File** → **New** (or press `Ctrl+N`)
2. Select a drawing tool from the **Home** tab
3. Click and drag on the canvas to draw
4. Save your work with **File** → **Save** (or press `Ctrl+S`)

---

## Drawing Tools

### Basic Tools

#### Pen Tool (P)
- **Purpose**: Freehand drawing
- **How to use**: Click and drag to draw continuous lines
- **Shortcut**: Press `P`
- **Options**: Adjust color and thickness in the Drawing tab

#### Line Tool (L)
- **Purpose**: Draw straight lines
- **How to use**: Click start point, drag to end point, release
- **Shortcut**: Press `L`
- **Preview**: Shows line preview while dragging

#### Rectangle Tool (G)
- **Purpose**: Draw rectangles and squares
- **How to use**: Click corner, drag to opposite corner, release
- **Shortcut**: Press `G` (via ribbon)
- **Options**: Toggle "Fill" checkbox for filled rectangles

#### Ellipse Tool (E)
- **Purpose**: Draw ellipses and circles
- **How to use**: Click corner of bounding box, drag to opposite corner
- **Shortcut**: Press `E`
- **Options**: Toggle "Fill" checkbox for filled ellipses

#### Eraser Tool (R)
- **Purpose**: Erase parts of your drawing
- **How to use**: Click and drag over areas to erase
- **Shortcut**: Press `R`
- **Note**: Erases to white background

### Advanced Tools

#### Fill Tool / Paint Bucket (F)
- **Purpose**: Fill connected areas with color
- **How to use**: Click on an area to fill it with the current color
- **Shortcut**: Press `F`
- **Note**: Fills all connected pixels of the same color

#### Text Tool (T)
- **Purpose**: Add text to your drawing
- **How to use**: 
  1. Press `T` or click Text button
  2. Configure font, size, style in the dialog
  3. Enter your text
  4. Click OK, then click on canvas to place text
- **Options**:
  - Font family selection
  - Font size (6-200pt)
  - Bold and Italic styles
  - Color selection

#### Footnote Tool
- **Purpose**: Create callout/dialog box shapes with text
- **How to use**:
  1. Click Footnote button in Advanced group
  2. Configure appearance in dialog:
     - Font family and size
     - Corner radius (roundness)
     - Pointer height
     - Text content
  3. Click OK, then drag on canvas to draw the callout
- **Features**:
  - Rounded rectangle with triangular pointer
  - Optional fill
  - Anti-aliased rendering
  - Customizable text inside

### Navigation Tools

#### Zoom In Tool (+)
- **Purpose**: Zoom into specific areas
- **How to use**: Click on canvas to zoom in at that point
- **Shortcut**: Click Zoom In button or use `Ctrl++`

#### Zoom Out Tool (-)
- **Purpose**: Zoom out to see more of the canvas
- **How to use**: Click on canvas to zoom out from that point
- **Shortcut**: Click Zoom Out button or use `Ctrl+-`

#### Pan Tool (H)
- **Purpose**: Move around the canvas when zoomed in
- **How to use**: Click and drag to pan the view
- **Shortcut**: Press `H`
- **Alternative**: Use scroll bars or mouse wheel

---

## File Operations

### Supported File Formats
- **BMP** (Bitmap): Uncompressed, large file size
- **JPG/JPEG** (JPEG): Compressed, smaller file size, lossy
- **PNG** (Portable Network Graphics): Compressed, lossless, supports transparency
- **GIF** (Graphics Interchange Format): Limited colors, supports animation

### Creating a New File
1. **File** → **New** or `Ctrl+N`
2. Default size: 800x600 pixels
3. To change size: **Drawing** → **Resize Canvas**

### Opening Files
1. **File** → **Open** or `Ctrl+O`
2. Browse to your file
3. Select and click Open
4. Large images are automatically optimized for performance

### Saving Files
- **Save** (`Ctrl+S`): Saves to current file
- **Save As** (`Ctrl+Shift+S`): Save with new name/format
- **First save**: Automatically prompts for file name and format

### Recent Files
- Access recently opened files from **File** → **Recent**
- Up to 10 recent files are remembered
- Click any file to reopen it quickly

### Auto-Backup & Recovery
- **Automatic backups** every 5 minutes
- **Crash recovery**: On restart, you'll be prompted to restore unsaved work
- **Backup location**: `%LocalAppData%\DrawingApp\Backups\`

---

## Keyboard Shortcuts

### File Operations
| Shortcut | Action |
|----------|--------|
| `Ctrl+N` | New file |
| `Ctrl+O` | Open file |
| `Ctrl+S` | Save file |
| `Ctrl+Shift+S` | Save As |

### Tools
| Shortcut | Tool |
|----------|------|
| `P` | Pen |
| `L` | Line |
| `E` | Ellipse |
| `R` | Eraser |
| `F` | Fill (Paint Bucket) |
| `T` | Text (opens dialog) |
| `H` | Pan |

### View & Navigation
| Shortcut | Action |
|----------|--------|
| `Ctrl++` or `Ctrl+Add` | Zoom In |
| `Ctrl+-` or `Ctrl+Subtract` | Zoom Out |
| `Ctrl+0` or `Ctrl+NumPad0` | Reset Zoom (100%) |
| `Ctrl+MouseWheel` | Zoom in/out at cursor |

### Help
| Shortcut | Action |
|----------|--------|
| `F1` | Show Help |

---

## Advanced Features

### Canvas Resizing
1. **Drawing** → **Resize Canvas**
2. Enter new width and height
3. Optional: Check "Maintain aspect ratio"
4. Click OK to apply

**Limits**: 1-10,000 pixels, max 100 megapixels total

### Zoom & Pan
- **Zoom levels**: 10% to 1000%
- **Mouse wheel zoom**: Hold `Ctrl` and scroll
- **Pan**: Use Pan tool or drag scroll bars
- **Reset zoom**: `Ctrl+0` or View → 100%

### Window Arrangement
When multiple documents are open:
- **Cascade**: Overlapping windows with offset
- **Tile Horizontal**: Stack windows vertically
- **Tile Vertical**: Arrange windows side-by-side

Access via **View** → **Window** group

### Status Bar
Shows real-time information:
- **Cursor Position**: X,Y coordinates on canvas
- **Image Size**: Current canvas dimensions
- **Current Tool**: Active drawing tool
- **Zoom Level**: Current zoom percentage
- **Status Messages**: Operation feedback

Toggle visibility: **View** → **Show/Hide** → **Status Bar**

### Context Menus
Right-click on canvas for quick access to:
- Zoom In/Out/Reset
- Clear Canvas
- Resize Canvas

---

## Settings & Preferences

### Accessing Settings
**Help** → **Settings** or click Settings button

### General Settings
- **Show status bar on startup**: Display status bar by default
- **Show tool panel on startup**: Display tool palette
- **Show properties panel on startup**: Display properties
- **Confirm before closing unsaved documents**: Safety prompt
- **Maximum recent files**: Number of files in recent list (1-20)
- **Clear recent files on exit**: Privacy option

### Drawing Settings
- **Default canvas width/height**: Size for new documents
- **Default pen thickness**: Initial thickness (1-100px)
- **Enable anti-aliasing by default**: Smooth edges
- **Enable fill by default**: Shapes filled or outlined

### Appearance Settings
- **Theme**: Light, Dark, or System Default
- **Show tooltips**: Help text on hover
- **Enable animations**: UI animations
- **Tooltip delay**: Milliseconds before tooltip appears

### Advanced Settings
- **Enable hardware acceleration**: GPU rendering
- **Enable undo/redo**: Command history (future feature)
- **Undo history limit**: Number of undo steps
- **Enable logging**: Debug logging
- **Log level**: Verbosity of logs

---

## Troubleshooting

### Application Won't Start
- Check system requirements: Windows 10/11, .NET 8.0
- Run as administrator
- Check logs in `%LocalAppData%\DrawingApp\logs\`

### Large Images Load Slowly
- Images >4096x4096 are automatically optimized
- Consider reducing image size before opening
- Check available memory

### Drawing is Laggy
- Reduce zoom level
- Close other applications
- Enable hardware acceleration in Settings
- Reduce canvas size

### File Won't Save
- Check disk space
- Verify write permissions to destination folder
- Try saving to a different location
- Check file path for invalid characters

### Lost Work After Crash
- On restart, click "Yes" when prompted to restore backup
- Backups are created every 5 minutes
- Manual backup location: `%LocalAppData%\DrawingApp\Backups\`

### Colors Look Wrong
- Check if high contrast mode is enabled
- Verify monitor color settings
- Try different theme in Settings

### Keyboard Shortcuts Don't Work
- Ensure application window has focus
- Check for conflicting software
- Verify keyboard layout (US English recommended)

---

## Accessibility Features

### High Contrast Mode
- Automatically detects Windows high contrast
- Manual toggle in Settings → Appearance
- Enhanced visibility for users with visual impairments

### Screen Reader Support
- Compatible with NVDA and JAWS
- Announces file operations and tool changes
- Enable in Settings → Advanced

### Keyboard Navigation
- Full keyboard support for all features
- Tab through UI elements
- Arrow keys for menu navigation
- Enter to activate buttons

---

## Tips & Best Practices

### Performance
1. Close unused documents to free memory
2. Save frequently to prevent data loss
3. Use appropriate file formats (PNG for graphics, JPG for photos)
4. Resize large images before editing

### Quality
1. Enable anti-aliasing for smooth shapes
2. Use higher zoom levels for detailed work
3. Save in PNG format to preserve quality
4. Use appropriate pen thickness for your canvas size

### Workflow
1. Use keyboard shortcuts for faster work
2. Customize settings to match your preferences
3. Organize files in folders
4. Use meaningful file names

---

## System Requirements

### Minimum
- **OS**: Windows 10 (64-bit)
- **RAM**: 4 GB
- **Disk Space**: 100 MB
- **.NET**: .NET 8.0 Runtime

### Recommended
- **OS**: Windows 11 (64-bit)
- **RAM**: 8 GB or more
- **Disk Space**: 500 MB
- **Display**: 1920x1080 or higher
- **GPU**: DirectX 11 compatible

---

## Support & Feedback

### Getting Help
- Press `F1` for quick help
- Check this manual for detailed information
- Review logs for error details

### Version Information
- **Version**: 1.0.0
- **Build**: Grade 10 Implementation
- **Framework**: .NET 8.0 with WPF
- **UI Framework**: Fluent.Ribbon

---

## Credits

### Technology Stack
- **.NET 8.0**: Application framework
- **WPF**: Windows Presentation Foundation
- **Fluent.Ribbon**: Modern ribbon UI
- **AvalonDock**: Docking panels
- **CommunityToolkit.Mvvm**: MVVM framework
- **SixLabors.ImageSharp**: Image processing
- **Serilog**: Logging framework

### Features
- Grade 10 implementation with all advanced features
- Comprehensive drawing tools
- Modern Ribbon interface
- Auto-backup and crash recovery
- Accessibility support
- Performance optimizations

---

**© 2024 Drawing Application. All rights reserved.**
