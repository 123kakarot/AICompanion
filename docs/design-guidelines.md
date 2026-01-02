# AICompanion Design Guidelines

## Design System Overview

**Version**: 2.1 - Full-Screen Dashboard with Dark Mode
**Last Updated**: 2026-01-01
**Design Philosophy**: Modern enterprise dashboard with professional aesthetics, dark mode support, smooth animations, and intuitive navigation.

---

## Color Palette

### Light Mode Colors

#### Primary Colors
- **Primary Purple**: `#667eea` - Main brand color, primary actions
- **Secondary Purple**: `#764ba2` - Accent color, gradients
- **Accent Purple**: `#f093fb` - Highlights, decorative elements

#### Backgrounds
- **Background**: `#FFFFFF` - Main content background
- **Background Secondary**: `#F5F7FA` - App background
- **Background Tertiary**: `#E8EDF2` - Subtle backgrounds
- **Surface**: `#FFFFFF` - Card surfaces
- **Surface Hover**: `#F9FAFB` - Hover state
- **Surface Active**: `#F3F4F6` - Active state

#### Text Colors
- **Text Primary**: `#1A1A2E` - Headings, important text
- **Text Secondary**: `#4A5568` - Body text, descriptions
- **Text Tertiary**: `#718096` - Secondary information
- **Text Disabled**: `#A0AEC0` - Disabled states

#### Borders & Utility
- **Border**: `#E2E8F0` - Card borders, dividers
- **Border Dark**: `#CBD5E0` - Emphasized borders
- **Success**: `#10B981` - Success states
- **Warning**: `#F59E0B` - Warning states
- **Danger**: `#EF4444` - Error states
- **Info**: `#3B82F6` - Info states

### Dark Mode Colors

#### Primary Colors
- **Primary Purple**: `#8B5CF6` - Brighter for dark backgrounds
- **Secondary Purple**: `#A78BFA` - Lighter accent
- **Accent Purple**: `#C4B5FD` - Highlights

#### Backgrounds
- **Background**: `#0F172A` - Main app background (dark blue)
- **Background Secondary**: `#1A1A2E` - Alternative background
- **Background Tertiary**: `#16213E` - Subtle backgrounds
- **Surface**: `#1E293B` - Card surfaces (slate)
- **Surface Hover**: `#2D3748` - Hover state
- **Surface Active**: `#334155` - Active state

#### Text Colors
- **Text Primary**: `#F1F5F9` - Headings (off-white)
- **Text Secondary**: `#CBD5E1` - Body text (light gray)
- **Text Tertiary**: `#64748B` - Secondary information
- **Text Disabled**: `#6B7280` - Disabled states

#### Borders & Utility
- **Border**: `#334155` - Card borders (darker)
- **Border Dark**: `#4B5563` - Emphasized borders
- **Success**: `#34D399` - Brighter green
- **Warning**: `#FBBF24` - Brighter orange
- **Danger**: `#F87171` - Brighter red
- **Info**: `#60A5FA` - Brighter blue

### Status Gradients
- **Purple Gradient**: `#667eea → #764ba2` (Light) / `#8B5CF6 → #6366F1` (Dark)
- **Success Gradient**: `#11998e → #38ef7d` (Light) / `#059669 → #34D399` (Dark)
- **Warning Gradient**: `#FF9800 → #FFB74D` (Light) / `#F59E0B → #FBBF24` (Dark)
- **Danger Gradient**: `#eb3349 → #f45c43` (Light) / `#DC2626 → #F87171` (Dark)

---

## Typography

### Font Family
- **System Font Stack**: Segoe UI, Tahoma, sans-serif (Windows native)
- **Fallback**: Arial, Helvetica, sans-serif

### Font Sizes
| Element | Size | Weight | Use Case |
|---------|------|--------|----------|
| Display | 28px | Bold | Welcome messages, page titles |
| Heading 1 | 18-20px | Bold | Section headers |
| Heading 2 | 16px | Bold | Subsection headers |
| Body | 14px | Regular/Medium | Main content |
| Caption | 13px | Regular | Descriptions, metadata |
| Label | 12px | Medium | Form labels, badges |
| Small | 11px | Regular | Timestamps, hints |
| Tiny | 10px | Regular | Version numbers, footnotes |

### Font Weights
- **Bold**: 700 - Headings, stats
- **SemiBold**: 600 - Buttons, emphasized text
- **Medium**: 500 - Navigation, labels
- **Regular**: 400 - Body text

---

## Layout Structure

### Grid System
- **Sidebar Width**: 240px (fixed)
- **Main Content**: Flexible width
- **Content Padding**: 32px (desktop), 24px (tablet), 16px (mobile)
- **Card Spacing**: 12px between cards
- **Section Spacing**: 24px between sections

### Breakpoints
- **Desktop**: 1440px+ (optimized for)
- **Laptop**: 1024px - 1439px
- **Tablet**: 768px - 1023px
- **Mobile**: 320px - 767px

### Responsive Behavior
- **Sidebar**: Collapses to hamburger menu on mobile
- **Stat Cards**: 4 columns → 2 columns → 1 column
- **Dashboard Grid**: 2 columns → 1 column
- **Content Padding**: Reduces from 32px to 16px

---

## Component Styles

### Cards
**Dashboard Card**:
- Background: White (`#FFFFFF`)
- Border: 1px solid `#E2E8F0`
- Corner Radius: 12px
- Padding: 24px
- Shadow: `0 0 16px rgba(0,0,0,0.06)`

**Stat Card**:
- Same as Dashboard Card
- Padding: 20px (slightly tighter)
- Hover: Shadow increases to `0 0 20px rgba(0,0,0,0.12)`
- Cursor: Pointer (clickable)

### Buttons

**Primary Button**:
- Background: Purple gradient (`#667eea → #764ba2`)
- Text: White
- Border: None
- Corner Radius: 8px
- Padding: 20px 12px (vertical, horizontal)
- Font: 14px, SemiBold
- Hover: Opacity 0.9
- Active: Opacity 0.8

**Secondary Button**:
- Background: Transparent
- Text: Purple (`#667eea`)
- Border: 2px solid purple
- Corner Radius: 8px
- Padding: 20px 12px
- Font: 14px, SemiBold
- Hover: Background `#F1F5F9`

**Navigation Button**:
- Background: Transparent (default), `#2D3748` (hover), Purple gradient (selected)
- Text: `#94A3B8` (default), `#E2E8F0` (hover), White (selected)
- Border: None
- Corner Radius: 8px
- Padding: 16px 12px
- Alignment: Left
- Font: 14px, Medium

### Badges
- Corner Radius: 4-12px (depending on size)
- Padding: 8px 10px (small), 12px 16px (medium)
- Font: 11-12px, SemiBold
- Background: Semantic colors with 10% opacity

### Progress Bars
- Height: 4px (small), 8px (medium)
- Background: `#E2E8F0` (track)
- Foreground: Semantic color (bar)
- Corner Radius: 2-4px
- Animation: Smooth width transitions

---

## Navigation Design

### Sidebar Structure
1. **Logo & Brand** (top)
   - Logo icon + "AICompanion" text
   - Version number below

2. **Main Menu**
   - Dashboard
   - AI Workers
   - Tasks
   - Projects
   - Live Monitor

3. **Settings Section** (bottom of menu)
   - Settings

4. **User Profile** (bottom)
   - Avatar
   - Name
   - Status

### Navigation States
- **Default**: Gray text, transparent background
- **Hover**: Light gray background, brighter text
- **Active**: Purple gradient background, white text
- **Disabled**: Reduced opacity (0.5)

---

## Dashboard Layout

### Top Bar
- Height: Auto (flexible based on content)
- Padding: 32px 20px
- Background: White
- Border Bottom: 1px solid `#E2E8F0`
- Contains:
  - Welcome message (left)
  - Quick action buttons (right)

### Stats Row
- 4 equal-width cards in a row
- Metrics: Total Tasks, Pending, Completed, Active Workers
- Each card shows: Label, Value (large), Subtitle

### Main Content (2-column grid)

**Left Column (2/3 width)**:
1. AI Workers Status Panel
   - Header with "View All" button
   - List of worker cards with avatars, energy bars, status badges

2. Task Queue Panel
   - Header with filter buttons
   - List of task cards with priority indicators, categories

**Right Column (1/3 width)**:
1. Recent Activity Feed
   - Timeline-style list with dots
   - Activity text + timestamp

2. Performance Metrics
   - Success Rate (with progress bar)
   - Avg. Completion Time (with progress bar)
   - Tasks This Week (with progress bar)

---

## Iconography

### Icon System
- **Emoji Icons**: Used for navigation and headers (temporary)
- **Preferred**: SVG icon library (Fluent UI Icons, Segoe MDL2 Assets)
- **Size**: 16px (small), 20px (medium), 24px (large)
- **Color**: Inherits from text color or semantic colors

### Navigation Icons
- Dashboard: 📊
- AI Workers: 🤖
- Tasks: 📋
- Projects: 📁
- Live Monitor: 📡
- Settings: ⚙️

**Note**: Replace emoji icons with proper SVG icons in production for professional appearance.

---

## Interaction Patterns

### Hover States
- **Cards**: Shadow increase, slight scale (optional)
- **Buttons**: Background change, opacity change
- **List Items**: Background color change
- **Transition**: 200ms ease for smooth animations

### Click States
- **Buttons**: Slightly reduced opacity or scale
- **Cards**: Navigate to detail view or expand
- **Navigation**: Change active state, load content

### Loading States
- **Skeleton Screens**: Show placeholder content
- **Spinners**: For small loading operations
- **Progress Bars**: For long-running tasks

---

## Accessibility

### Contrast Ratios
- **Normal Text**: 4.5:1 minimum (WCAG AA)
- **Large Text**: 3:1 minimum
- **UI Components**: 3:1 minimum

### Keyboard Navigation
- All interactive elements focusable with Tab
- Focus indicators: 2px outline, purple color
- Enter/Space activates buttons
- Esc closes modals/panels

### Screen Reader Support
- Semantic HTML elements where applicable
- ARIA labels for custom controls
- Descriptive button text (not just icons)

---

## Animation Guidelines

### Animation System

**Philosophy**: Smooth, purposeful animations that enhance UX without distracting. Follow Material Design motion principles.

### Timing Scale
```
Fast:       150ms - Hover states, small UI changes
Medium:     200ms - Card transitions, button presses
Standard:   300ms - Panel slides, theme transitions
Slow:       400ms - Page transitions, major layout changes
Very Slow:  500ms+ - Special effects only (use sparingly)
```

### Easing Functions
```
Ease Out (CubicEase):     Fast start, slow end - Enter animations
Ease In (CubicEase):      Slow start, fast end - Exit animations
Ease In-Out (CubicEase):  Smooth both ends - Hover states
Back Ease:                Slight overshoot - Playful interactions
Sine Ease:                Smooth, natural - Continuous loops
```

### Animation Types

**1. Fade Animations**
- Use for: Showing/hiding elements
- Duration: 200-300ms
- Properties: Opacity (0 to 1 or 1 to 0)

**2. Slide Animations**
- Use for: Panels, dialogs, notifications
- Duration: 300ms
- Properties: TranslateTransform (Y or X)
- Distance: 20-40px for subtle, 60-100px for dramatic

**3. Scale Animations**
- Use for: Hover effects, focus states
- Duration: 150-200ms
- Properties: ScaleTransform (1.0 to 1.02-1.05)
- Origin: Center (0.5, 0.5)

**4. Rotate Animations**
- Use for: Loading spinners, icon interactions
- Duration: 800ms-2s (continuous)
- Properties: RotateTransform (0° to 360°)

**5. Stagger Animations**
- Use for: List items, card grids
- Duration: 300ms per item
- Delay: 50-100ms between items
- Max items: 10 (avoid long sequences)

### Elevation/Shadow Animations
```
Level 0 → 1:  Subtle hover (150ms)
Level 1 → 2:  Card hover (200ms)
Level 2 → 3:  Active/focused (200ms)
Level 3 → 4:  Modal dialogs (300ms)
Level 4 → 5:  Floating elements (0ms, instant)
```

### Specific Use Cases

**Card Entrance (Load):**
```
- Opacity: 0 → 1 (300ms)
- TranslateY: 20 → 0 (300ms)
- Easing: Ease Out
```

**Card Hover:**
```
- Scale: 1.0 → 1.02 (200ms)
- Shadow: Elevation2 → Elevation3 (200ms)
- Easing: Ease Out
```

**Button Press:**
```
- Scale: 1.0 → 0.97 → 1.0 (100ms each)
- Easing: Ease In-Out
```

**Theme Transition:**
```
- All colors: Crossfade (300ms)
- Opacity: Brief flash to white/black (150ms)
- Easing: Ease In-Out
```

**Dialog Open:**
```
- Backdrop: Opacity 0 → 0.5 (200ms)
- Dialog Scale: 0.95 → 1.0 (300ms)
- Dialog Opacity: 0 → 1 (300ms)
- Easing: Back Ease (slight bounce)
```

**Toast Notification:**
```
- Entry: Slide from top + fade (300ms)
- Stay: 3-5 seconds
- Exit: Fade out (200ms)
```

### Avoid
- Layout-affecting properties (Width, Height, Margin)
- Excessive scale (>1.1 looks unnatural)
- Chained animations (>3 sequential steps)
- Animations on scroll (performance)
- Conflicting animations on same element
- Animations longer than 500ms (feels sluggish)

### Reduced Motion

Respect system accessibility settings:
```csharp
if (SystemParameters.ClientAreaAnimation == false)
{
    // Disable all animations
    animation.Duration = TimeSpan.Zero;
    // Or use instant transitions
}
```

### Performance Best Practices

**GPU-Accelerated Properties (60fps):**
- Opacity
- Transform (Translate, Scale, Rotate)
- RenderTransform

**CPU-Heavy Properties (avoid animating):**
- Width, Height
- Margin, Padding
- Background (gradients)
- BorderThickness

**Optimization Tips:**
- Cache composition for static elements
- Use hardware acceleration (`CacheMode="BitmapCache"`)
- Freeze Freezable objects where possible
- Dispose Storyboards after use

---

## Responsive Design

### Mobile Adaptations
- Sidebar becomes slide-out drawer
- Stats cards stack vertically (1 column)
- Dashboard grid becomes single column
- Reduce padding/margins
- Larger touch targets (44px minimum)

### Tablet Adaptations
- Sidebar remains visible (optional collapse)
- Stats cards in 2 columns
- Dashboard grid adjusts spacing
- Maintain desktop interaction patterns

---

## Design Tokens

### Spacing Scale
- **xs**: 4px
- **sm**: 8px
- **md**: 12px
- **lg**: 16px
- **xl**: 20px
- **2xl**: 24px
- **3xl**: 32px

### Border Radius Scale
- **sm**: 4px - Badges, small elements
- **md**: 8px - Buttons, inputs
- **lg**: 12px - Cards, panels
- **xl**: 16px - Large cards
- **full**: 9999px - Circular elements

### Shadow Scale
- **sm**: `0 0 8px rgba(0,0,0,0.04)`
- **md**: `0 0 16px rgba(0,0,0,0.06)`
- **lg**: `0 0 20px rgba(0,0,0,0.12)`
- **xl**: `0 4 32px rgba(0,0,0,0.16)`

---

## Implementation Notes

### WPF-Specific
- Use `LinearGradientBrush` for gradients
- `DropShadowEffect` for card shadows
- `ControlTemplate` for custom button styles
- `DataTrigger` for state-based styling
- `Storyboard` for animations

### Best Practices
- Define reusable styles in `Window.Resources`
- Use `StaticResource` for colors and brushes
- Implement MVVM pattern for data binding
- Keep XAML clean with meaningful names
- Comment complex styling logic

---

## Future Enhancements

### Phase 2
- Dark mode support (toggle in settings)
- Custom theme builder
- Animated chart components
- Advanced filtering UI
- Drag-and-drop task reordering

### Phase 3
- 3D visualization elements (Three.js-inspired)
- Particle effects for celebrations
- Advanced micro-interactions
- Real-time collaborative indicators
- Custom workspace layouts

---

## Design Resources

### Inspiration Sources
- **Dribbble**: Modern dashboard designs
- **Behance**: Enterprise UI patterns
- **Awwwards**: Award-winning interfaces
- **Mobbin**: Mobile app patterns (for responsive)

### Color Tools
- **Coolors**: Palette generation
- **Adobe Color**: Color harmony
- **WebAIM Contrast Checker**: Accessibility validation

### Prototyping
- **Figma**: Design system documentation
- **Adobe XD**: Interactive prototypes
- **Balsamiq**: Wireframing

---

## Changelog

### v2.0 (2026-01-01)
- Full-screen dashboard layout
- Left sidebar navigation
- 4-card stats row
- 2-column dashboard grid
- Modern professional aesthetic
- Enterprise color palette

### v1.0 (2025-12-XX)
- Small floating window design
- Purple gradient theme
- Robot character
- Chat bubble interface
- Voice input/TTS support
