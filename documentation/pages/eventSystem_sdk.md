\page eventSystem_sdk The Event System SDK

The most important part in project development, a system that is designed to easily create, modify, and control scripts in the editor

## Scenarios

The main system that controls all the scenarios in them is called  StepManager, it is here that all the steps of the scenario are executed, the transition between them and the execution of their functions on interactable objects

The scenarios in our implementation are a scriptable object file with a number of configurations

When opening a scenario, we can add steps to it. Steps are actually a place where some function will be called and some action will be called on the objects that you specify in the step.

It is important to note that all objects that interact in a scenario must be interactable (inherited from InteractableClass class) and it must also be registered, just add to it RegisterItemClass.

That is, to interact with the scenario, you need to follow these steps => create a new game object => create a new class to it that will be inherited from the InteractableObject class => Add RegisterItem class => Open scenario => Add step => Select some function => Add interactables object

Examples of interactable objects -
DoorWindowInteractable
DriverSeatInteractable
ElectricHornInteractable
FifthWheelSwitchInteractable