Singleton/Factory: I built three singletons preemptively, an audio manager which references the one used in my final project, 
a pool manager, which is a script that automatically creates one of the built in unity object pools when one of my factories spawns something
and a score manager to display update the UIscore and notify when score updates
I have an Ifactory interface which I've used to create my bullet and enemy factory, which seemed the most logical to have for this assignment and as previously mentioned automatically pool as a result of the object pool manager

Observer/state: I don't believe I have any state stuff implemented, I had a script for it but I have not used it anywhere. but for observer I have enemies notifying when they die and I have the score update notifying as well
enemy death notifies the and provides that enemies points to the player, and the points notify the UI to change.

Object Pooling: I don't believe dirty flag is anywhere, but as I mentioned my singleton automatically pool any objects created using the factories I've set up

Plugin: I am using the plugin Dotween, since it was simple enough to learn and provided more than enough versatility to the project

References: past projects, personal smaller projects, a set of scripts written preemptively earlier this week and https://github.com/chonky-gator/gator-logic
Unity object pool documentation
