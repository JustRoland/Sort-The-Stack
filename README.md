# Sort The Stack #
## Description ##
What started out as a learning project for mobile development became this simple game about sorting tiles based on color.<br/>
The game is playable on my itch.io page using this [link](https://justroland.itch.io/sort-the-stack).

## Learning Goals ##
* Touch controls
* Lightweight code
* Expandability

## Challenges ##
**Simple**: From a design standpoint, working with touch controls introduced the first layer of difficulties. The game needed to be easily understood and simple enough to be played using simple touch controls. Therefore the idea of dragging tiles onto their matching destination.

**Factory**: To keep performance high on any device, the visuals are kept simple and the number of active objects in the scene are at a minimum. This reduces the amount of overlap / distance calculations, ensuring maximum performance. To achieve this in a game where the player assumes they can interact with multiple objects at the same time, the game uses a trick to fake this feeling. Only the top object is made interactable, and it stays so until it reaches its destination, or until it resets. To achieve this, tiles are visually connected to an interactable object that is spawned on demand by a "factory". A factory can create items on demand, but instead of throwing them away when they are no longer needed, the factory disables them and stores them for future use. This limits the amount of instantiation calls to the bare minimum at the expense of some memory space. 

**Inheritance**: Clean code architecture was another focus for this project to offer readability and expandability. An organized hierarchy is a must and was well achieved in this project. The code also needed a readable and expandable approach, and for this case, inheritance offered a simple solution. New game modes can very easily be added by inheriting from the base class to add new rule sets and goals. 
