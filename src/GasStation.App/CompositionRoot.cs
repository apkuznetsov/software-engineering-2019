using System;
using GasStation.Bll.Services;
using GasStation.Bll.Services.Interfaces;
using GasStation.Data;
using SimpleInjector;

namespace GasStationMs.App
{
    // The only place where the desktop front end assembles its data access: a form asks for a
    // service interface, it does not create a context, a connection or a service itself. A service
    // receives a context factory, so every call opens the database file, does its work and releases
    // it again, which is what a form-based application expects.
    public static class CompositionRoot
    {
        private static readonly Lazy<Container> _container = new Lazy<Container>(Build);

        public static Container Container
        {
            get { return _container.Value; }
        }

        public static TService GetService<TService>() where TService : class
        {
            return Container.GetInstance<TService>();
        }

        // Called from Main: a broken registration or an unusable data file then shows up at startup
        // instead of inside a click handler that nobody can step through on a developer machine.
        public static void Initialize()
        {
            Container.Verify();
            GasStationDatabase.Migrate(Container.GetInstance<Func<GasStationContext>>());
        }

        private static Container Build()
        {
            var container = new Container();

            // What the container owns is the factory, not the context: a service opens the database,
            // does its work and disposes the context itself, so the container must not keep it alive.
            container.Register<Func<GasStationContext>>(
                () => () => new GasStationContext(), Lifestyle.Singleton);
            container.Register<IFuelService, FuelService>(Lifestyle.Transient);
            container.Register<ICarService, CarService>(Lifestyle.Transient);

            return container;
        }
    }
}
