# FinalExamSubmission

Shader 1: Space Background
<img width="1430" height="828" alt="image" src="https://github.com/user-attachments/assets/c81c02c4-86b5-4663-8ee6-8e44286735da" />

Stars made by sampling Generated Voronoi, applying a One Minus operation (1 - generated voronoi color), and applying an exponent of 128 to condense the voronoi into little spots.
Gradients made by sampling the green channel of the screen space UV, multiplied by the gradient color. The low gradient applies a One Minus operation to flip the result vertically.
Fog made through a generated procedural noise function scrolling over time multiplied by a movement vector. An ambient color is applied to the fog by multiplying the color to the fog value.

These results are added to eachother to produce the final result

Shader 2: Projectile
<img width="1076" height="677" alt="image" src="https://github.com/user-attachments/assets/90e2ed3f-7221-429e-a07d-c7bf277dbae0" />

2 Colors are given and linearily interpolated based on the distance from the vertex/surface to the center of the object. 
The distortion is given through the normal direction of the surface extruded by a random value, generated via Random.Range function given a seed of time * UV coordinates.
