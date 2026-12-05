using maxi_movie_mvc.Models;

namespace maxi_movie_mvc.Data
{
    public class DbSeeder
    {
        public static void Seed(MovieDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Peliculas.Any() || context.Plataformas.Any() || context.Generos.Any())
                return;

            var plataformas = new List<Plataforma>
            {
                new Plataforma {
                    Nombre = "Netflix",
                    Url = "https://www.netflix.com",
                    LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/0/08/Netflix_2015_logo.svg"
                },
                new Plataforma {
                    Nombre = "Prime Video",
                    Url = "https://www.primevideo.com",
                    LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/f/f1/Prime_Video.png"
                },
                new Plataforma {
                    Nombre = "Disney+",
                    Url = "https://www.disneyplus.com",
                    LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/3/3e/Disney%2B_logo.svg"
                },
                new Plataforma {
                    Nombre = "Max",
                    Url = "https://www.max.com",
                    LogoUrl = "https://upload.wikimedia.org/wikipedia/commons/0/0a/Max_logo.svg"
                }
            };
            context.Plataformas.AddRange(plataformas);

            var generos = new List<Genero>
            {
                new Genero { Descripcion = "Acción" },
                new Genero { Descripcion = "Comedia" },
                new Genero { Descripcion = "Drama" },
                new Genero { Descripcion = "Ciencia ficción" },
                new Genero { Descripcion = "Terror" },
                new Genero { Descripcion = "Animación" }
            };
            context.Generos.AddRange(generos);

            var peliculas = new List<Pelicula>
            {
                new Pelicula {
                    Titulo = "El secreto de sus ojos",
                    FechaLanzamiento = new DateTime(2009, 8, 13),
                    MinutosDuracion = 129,
                    Sinopsis = "Un empleado judicial retirado decide escribir una novela sobre un crimen que investigó hace veinticinco años y que nunca pudo dejar atrás.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=El%20secreto%20de%20sus%20ojos",
                    Genero = generos[2],
                    Plataforma = plataformas[0]
                },
                new Pelicula {
                    Titulo = "Relatos salvajes",
                    FechaLanzamiento = new DateTime(2014, 8, 21),
                    MinutosDuracion = 122,
                    Sinopsis = "Seis historias independientes de personas comunes que, empujadas al límite, pierden el control de la forma más desmedida.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Relatos%20salvajes",
                    Genero = generos[1],
                    Plataforma = plataformas[1]
                },
                new Pelicula {
                    Titulo = "Nueve reinas",
                    FechaLanzamiento = new DateTime(2000, 8, 31),
                    MinutosDuracion = 114,
                    Sinopsis = "Dos estafadores que se conocen por casualidad se meten en un negocio de una sola jornada: vender una plancha de estampillas falsificadas.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Nueve%20reinas",
                    Genero = generos[2],
                    Plataforma = plataformas[3]
                },
                new Pelicula {
                    Titulo = "Matrix",
                    FechaLanzamiento = new DateTime(1999, 3, 31),
                    MinutosDuracion = 136,
                    Sinopsis = "Un programador descubre que el mundo en el que vive es una simulación y se une a un grupo de rebeldes que lucha contra las máquinas.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Matrix",
                    Genero = generos[3],
                    Plataforma = plataformas[3]
                },
                new Pelicula {
                    Titulo = "Interestelar",
                    FechaLanzamiento = new DateTime(2014, 11, 7),
                    MinutosDuracion = 169,
                    Sinopsis = "Con la Tierra al borde del colapso, un grupo de astronautas viaja a través de un agujero de gusano en busca de un nuevo hogar para la humanidad.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Interestelar",
                    Genero = generos[3],
                    Plataforma = plataformas[1]
                },
                new Pelicula {
                    Titulo = "Mad Max: Furia en el camino",
                    FechaLanzamiento = new DateTime(2015, 5, 15),
                    MinutosDuracion = 120,
                    Sinopsis = "En un desierto postapocalíptico, una guerrera y un vagabundo huyen de un tirano a bordo de un camión blindado.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Mad%20Max",
                    Genero = generos[0],
                    Plataforma = plataformas[3]
                },
                new Pelicula {
                    Titulo = "El conjuro",
                    FechaLanzamiento = new DateTime(2013, 7, 19),
                    MinutosDuracion = 112,
                    Sinopsis = "Una pareja de investigadores paranormales ayuda a una familia aterrorizada por una presencia oscura en su nueva casa de campo.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=El%20conjuro",
                    Genero = generos[4],
                    Plataforma = plataformas[0]
                },
                new Pelicula {
                    Titulo = "Toy Story",
                    FechaLanzamiento = new DateTime(1995, 11, 22),
                    MinutosDuracion = 81,
                    Sinopsis = "Los juguetes de un chico cobran vida cuando nadie los ve, y la llegada de un nuevo muñeco pone en jaque al favorito de siempre.",
                    PosterUrlPortada = "https://placehold.co/300x450?text=Toy%20Story",
                    Genero = generos[5],
                    Plataforma = plataformas[2]
                }
            };
            context.Peliculas.AddRange(peliculas);

            context.SaveChanges();
        }
    }
}