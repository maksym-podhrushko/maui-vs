Pages we will implement
1. InfoPage

This satisfies the rubric requirement “Infoseite zum Programm”.

Content:

App name: VS – Vote & Scout
Swiss Studios description
Purpose of the app
Short explanation of the voting workflow
Logo/icon
2. FAQ / HelpPage

This satisfies the help/FAQ requirement.

Example questions:

What does “Scout” mean?
What does “Pass” mean?
What happens when a majority is reached?
What should I do if budget data is missing?
How does On Hold work?

Can be implemented with Expander from CommunityToolkit.Maui or simple collapsible sections.

3. ScoutPoolPage

Based on React ScoutPoolScreen.

Purpose:

Shows incoming talent requests.
Uses CollectionView.
Has tabs/filter buttons: All, Pending, Scouted.
Each item shows name, category, location, followers, budget, score, status badge.

This page satisfies the list/collection requirement.

4. RequestDetailsPage

Based on React RequestDetailsScreen.

Purpose:

Shows full profile of selected talent.
Avatar/image
Name, role, verification badge
2x2 stats grid: followers, engagement, budget, deadline
Campaign details
Rating progress bars
Team votes
Buttons: Pass, Scout This Talent
5. VotePage

Based on React VoteScreen.

Purpose:

Main voting screen.
Shows large talent card.
Buttons: Pass, Scout
Optional On Hold
Later we can add swipe gestures using PanGestureRecognizer.

This satisfies the core functional requirement: Swipe/button voting. The portfolio explicitly requires swipe left = Pass and swipe right = Scout.

6. AnalysisPage

Based on React AnalysisScreen.

Purpose:

Dashboard for Sarah/persona use case.
Shows:
reviewed count
scouted count
approval %
ranked candidates
vote breakdown
visual progress bars

The portfolio requires aggregated voting/dashboard views for meetings.

7. DealConfirmedPage

Based on React DealConfirmedScreen.

Purpose:

Shows deal confirmation when majority reached.
Displays selected talent card.
Shows next steps:
contract sent
kickoff date
brief shared
8. InputFormPage

This is important for LB2 because the rubric asks for an input mask with validation.

Controls to include:

Entry for talent name
Picker for category
Entry or Stepper for budget
DatePicker for deadline
Slider for brand fit score
CheckBox for verified account
Editor for comment

Validation:

Talent name required
Budget must be greater than 0
Deadline must be in the future
Category must be selected
Comment minimum length, for example 10 characters


Phase 1 — Project foundation

We create:

Colors
Global styles
Models
Mock data
Shell navigation
Base ViewModel

Goal: app compiles and can navigate between empty pages.

Phase 2 — Core pages

We implement:

ScoutPoolPage
RequestDetailsPage
VotePage
AnalysisPage
DealConfirmedPage

Goal: storyboard flow works from start to finish.

Phase 3 — LB2 required pages

We implement:

InfoPage
FaqPage
InputFormPage
SuccessPage
ErrorPage

Goal: grading requirements are covered.

Phase 4 — Styling polish

We match the Figma/React design:

dark background
blue headers
green success buttons
coral error/pass buttons
rounded cards
mobile spacing
progress bars
visual ranking cards
Phase 5 — Interaction logic

We add:

vote count updates
approval percentage calculation
on-hold status
form validation
success/error navigation
optional swipe gesture
Phase 6 — Final testing checklist

Before submission:

App starts on Android emulator.
At least 4 main pages work.
Info page exists.
FAQ/help page exists.
Input form validates at least 2 controls.
Success page repeats submitted data.
Error state guides the user.
List/CollectionView is used.
Images/logo/icon included.
Dark theme matches portfolio.
No overlapping UI on phone screen.