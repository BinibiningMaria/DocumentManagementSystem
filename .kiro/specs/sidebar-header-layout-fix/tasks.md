# Implementation Plan

- [ ] 1. Write bug condition exploration test
  - **Property 1: Bug Condition** - Content Area Adjusts to Sidebar State
  - **CRITICAL**: This test MUST FAIL on unfixed code - failure confirms the bug exists
  - **DO NOT attempt to fix the test or the code when it fails**
  - **NOTE**: This test encodes the expected behavior - it will validate the fix when it passes after implementation
  - **GOAL**: Surface counterexamples that demonstrate the bug exists
  - **Scoped PBT Approach**: For deterministic bugs, scope the property to the concrete failing case(s) to ensure reproducibility
  - Test that for any sidebar toggle event on desktop viewports (≥960px) where `_drawerOpen` state changes, the main content area's left margin adjusts to 281px when sidebar is open and 1rem when closed
  - Test that the header's width adjusts to `calc(100% - 282px)` and left margin to 281px when sidebar is open
  - Test that transitions occur smoothly with 300ms duration
  - Test implementation details from Bug Condition in design: `input.action == "sidebar_toggle" AND viewportWidth >= 960 AND (_drawerOpen state changes) AND (mainContentLeftMargin remains unchanged OR headerWidth remains unchanged)`
  - The test assertions should match the Expected Behavior Properties from design
  - Run test on UNFIXED code
  - **EXPECTED OUTCOME**: Test FAILS (this is correct - it proves the bug exists)
  - Document counterexamples found to understand root cause (e.g., "main content padding-left remains 1rem when sidebar opens", "header width does not adjust when sidebar toggles")
  - Mark task complete when test is written, run, and failure is documented
  - _Requirements: 2.1, 2.2, 2.3, 2.4_

- [ ] 2. Write preservation property tests (BEFORE implementing fix)
  - **Property 2: Preservation** - Mobile Overlay Behavior Unchanged
  - **IMPORTANT**: Follow observation-first methodology
  - Observe behavior on UNFIXED code for non-buggy inputs (viewport width < 960px, non-toggle interactions)
  - Write property-based tests capturing observed behavior patterns from Preservation Requirements:
    - Mobile/tablet overlay behavior (<960px) with sidebar as dismissible overlay drawer
    - Sidebar width on mobile: `calc(100% - 1.5rem)` with appropriate positioning
    - Navigation link active states, hover effects, and click handlers work identically
    - User authentication display in header (role chip, user name, logout button) renders correctly
    - Default sidebar state on page load is open (`_drawerOpen = true`)
    - Sidebar scrolling behavior with `overflow-y: auto` when content exceeds viewport height
    - All existing visual styling (colors, borders, shadows, glassmorphism effects) remains unchanged
  - Property-based testing generates many test cases for stronger guarantees
  - Run tests on UNFIXED code
  - **EXPECTED OUTCOME**: Tests PASS (this confirms baseline behavior to preserve)
  - Mark task complete when tests are written, run, and passing on unfixed code
  - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.6_

- [ ] 3. Fix for sidebar header layout coordination

  - [ ] 3.1 Add dynamic class binding to MainLayout.razor
    - Open `Components/Layout/MainLayout.razor`
    - Add `Class="@GetContentClass()"` attribute to `MudMainContent` component
    - Add `Class="@GetAppBarClass()"` attribute to `MudAppBar` component
    - Create `GetContentClass()` helper method that returns `"main-content-shell drawer-open"` when `_drawerOpen == true`, otherwise `"main-content-shell"`
    - Create `GetAppBarClass()` helper method that returns `"appbar-glass drawer-open"` when `_drawerOpen == true`, otherwise `"appbar-glass"`
    - _Bug_Condition: isBugCondition(input) where input.action == "sidebar_toggle" AND viewportWidth >= 960 AND (_drawerOpen state changes) AND (mainContentLeftMargin remains unchanged OR headerWidth remains unchanged)_
    - _Expected_Behavior: For any sidebar toggle event on desktop viewports (≥960px), the layout SHALL adjust main content area's left margin to 281px when open and 1rem when closed, and SHALL adjust header's width to calc(100% - 282px) and left margin to 281px when open, with smooth 300ms transitions_
    - _Preservation: Mobile overlay behavior, navigation functionality, authentication display, default sidebar state, scrolling behavior, and visual styling must remain unchanged_
    - _Requirements: 2.1, 2.2, 2.3, 2.4, 3.1, 3.2, 3.3, 3.4, 3.5, 3.6_

  - [ ] 3.2 Add desktop drawer-open styles to app.css
    - Open `wwwroot/app.css`
    - Add media query for desktop viewports: `@media (min-width: 960px)`
    - Inside media query, add `.main-content-shell.drawer-open` with `padding-left: 281px` (280px sidebar + 1px border)
    - Inside media query, add `.appbar-glass.drawer-open` with `width: calc(100% - 282px)` and `margin-left: 281px`
    - Add CSS transitions to `.main-content-shell`: `transition: padding-left 300ms ease-in-out`
    - Add CSS transitions to `.appbar-glass`: `transition: width 300ms ease-in-out, margin-left 300ms ease-in-out`
    - Verify mobile media query (@media max-width: 959.98px) resets padding and margins to original values regardless of `.drawer-open` class
    - _Bug_Condition: isBugCondition(input) where input.action == "sidebar_toggle" AND viewportWidth >= 960 AND (_drawerOpen state changes) AND (mainContentLeftMargin remains unchanged OR headerWidth remains unchanged)_
    - _Expected_Behavior: For any sidebar toggle event on desktop viewports (≥960px), the layout SHALL adjust main content area's left margin to 281px when open and 1rem when closed, and SHALL adjust header's width to calc(100% - 282px) and left margin to 281px when open, with smooth 300ms transitions_
    - _Preservation: Mobile overlay behavior, navigation functionality, authentication display, default sidebar state, scrolling behavior, and visual styling must remain unchanged_
    - _Requirements: 2.1, 2.2, 2.3, 2.4, 3.1, 3.2, 3.3, 3.4, 3.5, 3.6_

  - [ ] 3.3 Verify bug condition exploration test now passes
    - **Property 1: Expected Behavior** - Content Area Adjusts to Sidebar State
    - **IMPORTANT**: Re-run the SAME test from task 1 - do NOT write a new test
    - The test from task 1 encodes the expected behavior
    - When this test passes, it confirms the expected behavior is satisfied
    - Run bug condition exploration test from step 1
    - **EXPECTED OUTCOME**: Test PASSES (confirms bug is fixed)
    - Verify main content area left margin adjusts to 281px when sidebar opens and 1rem when closed
    - Verify header width adjusts to `calc(100% - 282px)` and left margin to 281px when sidebar opens
    - Verify transitions occur smoothly with 300ms duration
    - _Requirements: 2.1, 2.2, 2.3, 2.4_

  - [ ] 3.4 Verify preservation tests still pass
    - **Property 2: Preservation** - Mobile Overlay Behavior Unchanged
    - **IMPORTANT**: Re-run the SAME tests from task 2 - do NOT write new tests
    - Run preservation property tests from step 2
    - **EXPECTED OUTCOME**: Tests PASS (confirms no regressions)
    - Confirm mobile overlay behavior (<960px) still works correctly
    - Confirm navigation link interactions work identically
    - Confirm authentication display renders correctly
    - Confirm default sidebar state, scrolling behavior, and visual styling unchanged
    - Confirm all tests still pass after fix (no regressions)
    - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.6_

- [ ] 4. Checkpoint - Ensure all tests pass
  - Ensure all tests pass, ask the user if questions arise.
