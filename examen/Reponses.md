Question 1 : Pour ajouter le ferry il faudrait dans le cas d'une factory Method ajouter une nouvelle classe de produit CommandeFerry car les attrivuts de base ne change pas, il n'y a pas besoin de trop changer les attributs de Reservation juste pour lui en regardant l'exemple de la question les paramètres existent déjà.

Question 2 : Il y a un contrôle de fin à chaque étape, dans ce cas il a beaucoup de paramètres optionneles et il peut être construit dans un autre précis (voir les tests dans le code), un cas qui ne servirait à rien serait sur un builder d'une structure simple par exemple 2 parties qui sont tous les obligatoires et qui ne dépendent pas l'un de l'autre donc les 2 devraient être initialisé et chacun peut être le premier à être crée en premier.

Question 3 : Il faudrait juste changer le AdaptateurHotelio car le code est censé passé par lui de base, il faudra faire la conversion ici, c'est cette partie qui ressort les offres donc ce qui doit être affiché. Le fait qu'il traite de l'absence d'offre fait qu'il fait 2 tâchess au même endroit ce qui n'est pas une bonne façon de travailler sur le long terme.

Question 4 : Dans l'ancien cas avec les 3 options possibles il aurait fallu en tout 3^3 soit 9 classes dans mon cas 3 suffisent.
Les formules Assurance(Transfert(séjour)) et  Transfert(Assurance(séjour)) n'ont pas toujours le même prix, le cas de Assurance fait une multiplication donc seulement l'ordre de la formule ce n'est pas la même chose, pour garantir de suivre l'ordre du commercial il faudrait changer le code pour faire une condition sur l'assurance vérifier si elle choisie et si oui la faire englobante du total.

Question 5 : Un nouvel observer pour ce cas, modifié la classe vol, les autres reçoivent aussi la même notif.
Il faudrait séparer les différents utilisateurs pour que 2 personnes avec des vols différents ne soient pas dans la même liste.

Question 6 : Pour le point sur les options dès qu'il s'agit d'éléments pouvant être ajouté à une classe en optionnel j'utiliserai decorator, pour le fait d'être prévenu sur un certain état qui change comme celui-ci je chosirai l'observateur. Si on prends les exemples de cette seamine je ne suis pas allé jusqu'au observateur mais je sais que l'option de GPS existe il faudrait juste rajouter des Decorator d'options en plus