# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
For the longest time I had a hard time trying to get the bubble (katamari) to pick up stuff. I was able to move it around sure, but it would knock into objects and instead of picking them up, it would just knock it over like a bowling ball. At first I thought the issue was with my scripting (collectible in particular) because I wasn't sure if they were being registered as collectibles. Side note, I was also using the gray assets for a while before I discovered the prefabs. Glad I fixed that so my world wasn't all gray. In examining my collectible class, I made sure that each collectible had the correct rarity value assigned and that its Collider and Rigidbody components were configured properly. I also looked at how the player's Katamari interacted with the collectible objects, since the pickup mechanic depended on detecting collisions between them. I realized that the problem was not necessarily the rarity system itself, but how the Katamari was detecting and interacting with objects in the scene.
This brings me back to the colliders...I was not aware until a while that it needed TWO colliders - one to make sure it did not fall through the floor (this was done many times, rip my bubble that would clip through the floor) and one to collide with objects to be able to pick them up. To solve this, I went back into Unity's inspector and examined the katamari's components. After adding and configuring the second collider, I tested the Katamari again to see if it could properly detect and collect items. This fixed the issue, and the pickup mechanic started working as intended. My thought process was to stop assuming that every technical issue had to come from my scripts and instead investigate how the GameObjects and their components were set up in Unity. This definitely made progressing in my game frustrating.
+ Another problem I had was the jumping animation was being spammed off the rip despite no input to jump! This one also took a while to fix...

### Milestone 2
A problem I had for milestone 2 was probably implementing the VFX as sad as that sounds. I was playing around with the particle effect for a while because I had forgotten to play around with the tile settings. For the longest time I had the particle playing with all four smoke bubbles in a line rather than just one at a time (if that makes sense?) Now I know how to use assets that have multiple designs on it. It's similar to Godot's method in a way. It also took me embarrassingly long to realize that I needed to delete the particle thing off of the hierarchy; I was very confused why there was a trail of smoke coming from a random place in the terrain.  Other than that, I think that everything was pretty straight forward. Most of the harder work was in milestone 1. However the biggest BIGGEST problem I had was the NPC running away. I think I spent 3 hours just on this part. I even asked a classmate for help and was considering asking a TA during their office hours. I was very confused because my code was set up right and my terrain had a navMesh surface AND it was baked. I spent forever debugging. I even had to consult AI...to which no help obviously. I finally had the bright idea that maybe it was the terrain itself...and it was. For some reason, the NPC did not like all of my nicely rounded hills and prefers a straight, flat environment. That is why my milestone1 and milestone2 terrains look so different. I was not sure of any other fixes other than changing the terrain, so I had to change it sadly. 

## Playtesting Reports
### Milestone 1
#### Report 1
https://mikebop.itch.io/final3d-milestone1
hi, i playtested your build! it looks pretty good so far and honestly it looks like its almost done... i can definitely feel a difference with the milestone 2 additions. here are some things i noticed:
- the jump animation plays more than once when jumping (your animation clip might be looping, i recently just fixed mine)
- the npcs seem to be... spinning/stumbling around? they do move away from the player, but after chasing them for a bit when i was testing they were spinning in circles instead of running forward while still moving lol idk maybe its supposed to be like that
- at one point the camera was clipped to where i could see the inside of the surrounding hills

otherwise, i think this is already a pretty solid build. i didnt notice really anything else. :chii_money:

#### Report 2
https://randomroll14.itch.io/final2d
hi, i play tested your build! i really like the look of it so far, but here are some possible bugs ive found other than the double kick bug:
- the end game ui does not pop up? im not seeing that a requirement for milestone 1, but like the person above said, there is no replay-ability yet
- when i was switching between tabs (to look at the requirements) when i tabbed back in i could not jump despite still being on the ground entirely (i think its similar to what the person above said as well) but i was able to fix it by reloading the page
- timer goes past 0 but eh not a big deal the game ends/stops player input either way

other than that it seems pretty solid and i didn't see anything else :)

### Milestone 2
#### Report 1
https://acrodream1.itch.io/final-milestone-2
hi, I've playtested your game! i like the little preview you have in your embed lol its so cute! some notes:
- i like the usage of the little hamster npc
- you might want to freeze the rotation of the npcs on x/z or something similar, when they run away they tend to spin in circles while moving in an outward direction
- when i ran into a hill towards the outer edges of the map my katamari disappeared :chiikawa_sigh: i think the map ate it </3

otherwise it looks good and meets all of the milestone 2 requirements as far as im aware!

#### Report 2
https://randomroll14.itch.io/final-2d-milestone2
hey, i playtested your game! i honestly dont really have any notes to be honest; the game is really polished. the only issue i ran into once out of the 5 times i replayed it is that at one point i couldn't jump in the bottom right corner of the map but i was able to fix it just by running to another point in the map and it worked and then it didn't happen again... really good! it seems to meet all the milestones for the 2d final. shrimp!! 🦐

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
