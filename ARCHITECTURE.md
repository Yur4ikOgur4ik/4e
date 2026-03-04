# Drawing Application Architecture Plan

## Target Grade & Framework Selection

**Recommended Target: Grade 9-10**
- **Framework**: WPF (Windows Presentation Foundation) or .NET MAUI
- **Rationale**: 
  - Better support for modern UI patterns
  - Superior graphics rendering capabilities
  - Built-in support for docking panels (Grade 9)
  - Ribbon UI support available (Grade 10)
  - Better performance for drawing operations

## Application Architecture

### Core Components

```
DrawingApp/
├── Models/
│   ├── DrawingDocument.cs
│   ├── ToolSettings.cs
│   └── CanvasSettings.cs
├── Views/
│   ├── MainWindow.xaml
│   ├── DrawingCanvas.xaml
│   ├── ToolPalette.xaml
│   ├── PropertyPanel.xaml
│   └── Dialogs/
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── DrawingViewModel.cs
│   ├── ToolViewModel.cs
│   └── DialogViewModels/
├── Services/
│   ├── FileService.cs
│   ├── DrawingEngine.cs
│   ├── ToolService.cs
│   └── DialogService.cs
├── Tools/
│   ├── Base/
│   │   └── DrawingTool.cs
│   ├── PenTool.cs
│   ├── LineTool.cs
│   ├── EllipseTool.cs
│   ├── EraserTool.cs
│   ├── TextTool.cs
│   ├── FillTool.cs
│   └── ZoomTool.cs
├── Utilities/
│   ├── ImageProcessor.cs
│   ├── GeometryHelper.cs
│   └── ExceptionHandler.cs
└── Resources/
    ├── Icons/
    ├── Cursors/
    └── Styles/
```

### MVVM Pattern Implementation

- **Models**: Data structures (documents, settings, tools)
- **Views**: XAML UI components with data binding
- **ViewModels**: Business logic and state management
- **Services**: Cross-cutting concerns (file I/O, drawing operations)

## UI/UX Layout Design

### Main Window Structure
```
┌─────────────────────────────────────────────────────────┐
│ Menu Bar (File, Edit, View, Tools, Help)              │
├─────────────────────────────────────────────────────────┤
│ Tool Bar (Standard + Drawing Tools)                    │
├─────────────────────────────────────────────────────────┤
│ ┌─────────────┐ ┌─────────────────────────────────────┐ │
│ │ Tool Panel  │ │ Drawing Canvas (Dockable Tab)       │ │
│ │             │ │                                     │ │
│ │ • Pen       │ │                                     │ │
│ │ • Line      │ │                                     │ │
│ │ • Ellipse   │ │                                     │ │
│ │ • Eraser    │ │                                     │ │
│ │ • Text      │ │                                     │ │
│ │ • Fill      │ │                                     │ │
│ │ • Zoom      │ │                                     │ │
│ │             │ │                                     │ │
│ │ Properties: │ │                                     │ │
│ │ • Color     │ │                                     │ │
│ │ • Thickness │ │                                     │ │
│ │ • Fill      │ │                                     │ │
│ └─────────────┘ └─────────────────────────────────────┘ │
├─────────────────────────────────────────────────────────┤
│ Status Bar (Position: 0,0 | Size: 800x600 | Tool: Pen) │
└─────────────────────────────────────────────────────────┘
```

## Feature Implementation Plan

### Grade 4-5 Features (Core Functionality)
1. **Menu System**
   - File: New, Open, Save, Save As, Exit
   - Edit: Undo, Redo, Clear
   - View: Zoom, Toolbars, Status Bar
   - Tools: Pen, Line, Ellipse, Eraser, Text, Fill
   - Help: About

2. **Toolbar Implementation**
   - Standard toolbar (New, Open, Save, Undo, Redo)
   - Drawing tools toolbar
   - Context-sensitive enabling/disabling
   - Tooltips for all buttons

3. **Hotkeys**
   - Ctrl+N: New
   - Ctrl+O: Open
   - Ctrl+S: Save
   - Ctrl+Shift+S: Save As
   - Ctrl+Z: Undo
   - Ctrl+Y: Redo
   - Delete: Clear

4. **Basic Drawing Tools**
   - Pen tool with variable color and thickness
   - Real-time drawing preview

5. **File Operations**
   - Save/Load: BMP, JPG, PNG
   - Extension filters
   - Save vs Save As logic

### Grade 6-7 Features (Enhanced Drawing)
1. **Advanced Tools**
   - Line tool with preview
   - Ellipse tool (filled/unfilled)
   - Eraser with radius
   - Shape preview during drawing

2. **UI Enhancements**
   - Dynamic cursor changes
   - Status bar with position, size, tool info
   - Canvas resize dialog
   - Save prompt on close

### Grade 8 Features (Professional Tools)
1. **Zoom Tools**
   - Zoom In/Out without distortion
   - Text tool
   - Paint Bucket fill tool

2. **Advanced Drawing**
   - Custom shape drawing (based on LMS specification)

### Grade 9 Features (Advanced UI)
1. **Dockable Interface**
   - DockPanel Suite integration
   - Tabbed documents
   - Floating tool panels

### Grade 10 Features (Modern UI)
1. **Ribbon Interface**
   - Microsoft Office-style ribbon
   - Contextual tabs
   - Gallery controls

## Technical Implementation Details

### Drawing Engine
- **Canvas**: WPF Canvas or InkCanvas for high-performance drawing
- **Rendering**: Direct2D or SkiaSharp for optimal performance
- **Layers**: Support for multiple drawing layers
- **Undo/Redo**: Command pattern with stack-based history

### File Handling
- **Formats**: 
  - BMP: System.Drawing.Bitmap or ImageSharp
  - JPG/PNG: ImageSharp for better quality control
- **Compression**: Configurable JPEG quality
- **Metadata**: Preserve image metadata when possible

### Exception Handling Strategy
```csharp
// Global exception handler
AppDomain.CurrentDomain.UnhandledException += GlobalExceptionHandler;

// Service-level try-catch with logging
public class FileService {
    public Result<Image> LoadImage(string path) {
        try {
            // File loading logic
            return Result.Success(image);
        } catch (FileNotFoundException ex) {
            _logger.LogError(ex, "File not found: {Path}", path);
            return Result.Failure<Image>("File not found");
        } catch (Exception ex) {
            _logger.LogError(ex, "Failed to load image: {Path}", path);
            return Result.Failure<Image>("Failed to load image");
        }
    }
}
```

### Performance Considerations
- **Virtualization**: For large canvases
- **Caching**: Rendered tiles for zoom operations
- **Async Operations**: File I/O and complex processing
- **Memory Management**: Proper disposal of bitmap resources

## Development Phases

### Phase 1: Foundation (Grade 4-5)
1. Set up WPF project structure
2. Implement basic MVVM architecture
3. Create main window with menu and toolbar
4. Implement pen tool with color/thickness
5. Add basic file operations

### Phase 2: Enhanced Drawing (Grade 6-7)
1. Add line and ellipse tools
2. Implement eraser functionality
3. Add shape preview and cursor changes
4. Implement status bar and canvas resize
5. Add save prompts and exception handling

### Phase 3: Professional Features (Grade 8)
1. Implement zoom tools
2. Add text tool
3. Implement paint bucket fill
4. Add custom shape drawing

### Phase 4: Advanced UI (Grade 9)
1. Integrate docking framework
2. Implement tabbed documents
3. Add floating tool panels

### Phase 5: Modern UI (Grade 10)
1. Implement ribbon interface
2. Add contextual tabs
3. Enhance user experience

## Technology Stack Recommendations

- **Framework**: WPF (.NET 6/7/8)
- **UI Library**: MahApps.Metro or ModernWPF for modern styling
- **Docking**: DockPanel Suite or AvalonDock
- **Imaging**: ImageSixSharp for cross-platform image processing
- **MVVM**: CommunityToolkit.Mvvm
- **Logging**: Serilog
- **Testing**: xUnit with WPF testing helpers
- **Build**: MSBuild with CI/CD pipeline

This architecture provides a solid foundation for achieving Grade 9-10 while maintaining clean, maintainable code structure.
