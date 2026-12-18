## Intro
This is our **First** prototype under SwagMaster Interactive 2026. This prototype was made to test how well a more mobile-designed game would run and feel on an arcade system, but also to test how well a player can adapt to their virtual surroundings and how they can adjust their thinking and playstyle to that change. We felt that placing the player in a more office-style play area would support the aesthetic of boredom turning into fun, using something we all do to pass the time: throwing a paper ball into the trash bin.

## Technology
Game engine: Unity (v2022.3.62f2)

Coding language: C#

Assets: Diogo's own Assets and Unity Asset Store

Repository host: GitHub

## Objective Statement
The objective of this game is to test how accurately players can judge and adjust their throwing direction and force when faced with changing environmental conditions. By varying the fan’s wind speed, direction, and rotation, the game aims to explore how external forces affect projectile accuracy and how well players can adapt their throwing techniques to hit a target.

**Objective statement question:** "How well can a player adapt to their virtual surroundings, and how can they adjust their thinking and playstyle to that change?"



## Design Rationale
If this prototype were to be part of a larger game, it could be used as a fun arcade-style game where players test their throwing accuracy. Different levels could introduce new challenges, such as changing wind speeds, different fan directions, and moving targets. Players would need to adjust their throws to improve their accuracy and achieve higher scores.


## Metric Research and References
The main things we want to measure are:

-   **Throwing Accuracy:** How often players successfully get the paper ball into the bin.
    
-   **Player Controls:** How easy it is for players to aim and throw the ball.
    
-   **Wind Changes:** How well players adjust their throws when the fan changes direction or speed.
    
-   **Difficulty:** How difficult players find the game.
    
-   **Player Enjoyment:** Whether players enjoy the game and want to keep playing.

### **Playtest Findings**

1.  Changes made after Playtest 1
    
    1.  Added ball and game reset buttons
    2.  Added UI indicator for throw force and direction
    3.  Prevented ball from being throwable after already being thrown
    
    Changes made after Playtest 2
    
    1.  Added UI text for controls
    2.  Updated scene (now includes all walls)
    3.  Fixed double scoring due to the ball bouncing inside the bin
    
2.  For this section, we used the weight of a single sheet of paper, with dimensions roughly estimated based on the real paper ball size, and the ball's drag coefficient was based on the drag coefficient of spheres. The bin's measurement/size was based on dimensions of similar bins from real bin manufacturers

## Playtesting Notes & Iteration

**First Playtest Notes:**

Wants to see a power bar as a visual indicator.

Show where the ball should land if pulling on the mouse to line up the shot.

It's hard to judge how the fan will feel since it's not in the game yet.

Make it so that the player can see how far back they need to pull as well.

Deviate from the idea of the arc showing the path. I think simply just showing the direction should be enough, along with a power bar.

Possibly add lives/throws.

Ball goes through the bin.

  

The ball throwing was easy to use, but it needs an indicator, and it's too easy to understand.

Yes, it behaved as expected; felt light, felt accurate to the ball.

Definitely needs visuals for where the ball should go and the power bar.

Quick reset button, preferably (press space to reload scene manager).

**Second Playtesting Notes:**

Connor Feedback: The main game mechanic is hard to control with little indicator on where the Paper Ball goes. The Resets with Alt F4 are quick; however, it would be nice if a Reset Button was added. Other than that, it is decent.

Jameson Feedback: A visual indicator for how hard the paper ball is and where the paper ball is being aimed is very needed. It's hard to say if the Objective Statement has been answered with this current prototype, as the environmental modifiers have yet to be implemented. The collision on the back wall of the bin is a bit wonky, as I noticed at some point the ball clipped through it. As far as I can tell, the paper ball behaves like I'd imagine a paper ball would. A button to reset throwing the ball would be a nice addition; just a nitpick of having to ALT+F4 is all

Tim Feedback: if the ball rolls off the platform, it doesn't respawn, making the only way to retry is alt f4; therefore, either implement a restart system like the ball automatically resetting to the start position or a keybind to spawn a new ball. Unknown if intentional: the ball is still able to be flung on the ground; the ball can be aimed, but it appears you aim by using the mouse from the back, which can be confusing at first. Unknown if intentional: the ball can be launched backwards via dragging the mouse upwards; the ball can still be launched out of the bin if launched hard enough

## Citations/Sources
**Asset Sourcing:**

 1. **Fire Alarm** – thelegocri. (n.d.). _United Security Products FHS-24 Fire Alarm_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/united-security-products-fhs-24-fire-alarm-aaa0d47516e94c7ab72911af9d7a4dcd](https://sketchfab.com/3d-models/united-security-products-fhs-24-fire-alarm-aaa0d47516e94c7ab72911af9d7a4dcd?utm)

 2. **Paper** – osamamon. (n.d.). _Crumpled Paper_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/crumpled-paper-74e788457d6f4536a0dfaa40564d600a](https://sketchfab.com/3d-models/crumpled-paper-74e788457d6f4536a0dfaa40564d600a?utm)

 3. **Folder** – Mehdi Shahsavan. (n.d.). _Folder - 3MB_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/folder-3mb-daed6881547043b6b522c4c83590bf03](https://sketchfab.com/3d-models/folder-3mb-daed6881547043b6b522c4c83590bf03?utm)

 4. **Office Prop Pack** – crazyshroomz. (n.d.). _Office Props Pack_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/office-props-pack-260ff7a37a674505903708a0dc513e7e](https://sketchfab.com/3d-models/office-props-pack-260ff7a37a674505903708a0dc513e7e?utm)

 5. **Storage Box** – Freepoly.org. (n.d.). _Storage Box_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/storage-box-freepolyorg-0c51ccb7d7c34db8a0c63adfd8fe3092](https://sketchfab.com/3d-models/storage-box-freepolyorg-0c51ccb7d7c34db8a0c63adfd8fe3092?utm)

 6. **Water Cooler** – (n.d.). _Water Cooler_ [3D model]. Sketchfab.  
[https://sketchfab.com/3d-models/water-cooler-4b88c4c4e94c497ca39f831f374e89fc](https://sketchfab.com/3d-models/water-cooler-4b88c4c4e94c497ca39f831f374e89fc?utm)

7. **Desk Fan** – vaulted.dev. (2023, September 10). _Desk Fan_ [3D model]. Sketchfab.

[https://sketchfab.com/3d-models/desk-fan-ccb51c41c6fa439da7ad518240476c34](https://sketchfab.com/3d-models/desk-fan-ccb51c41c6fa439da7ad518240476c34?utm)

The rest of the assets were all made by Diogo.
