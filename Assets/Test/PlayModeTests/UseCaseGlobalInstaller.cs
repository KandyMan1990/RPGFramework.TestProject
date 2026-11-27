using System.Threading.Tasks;
using RPGFramework.Core.SharedTypes;
using RPGFramework.DI;
using RPGFramework.Field;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The game's own global installer with the router swapped for the tests', which adds one route to the game's; keeps
    /// the resolver for the tests to read the game's services through, and the container, to bind a follower driver a
    /// use case plays with, as a game's global installer would.
    /// </summary>
    internal sealed class UseCaseGlobalInstaller : GlobalInstallerBase
    {
        private GlobalInstallerBase m_Game;
        private IDIResolver         m_Resolver;
        private IDIContainer        m_Container;

        internal IDIResolver Resolver => m_Resolver;

        internal static UseCaseGlobalInstaller Create(GlobalInstallerBase game)
        {
            UseCaseGlobalInstaller installer = CreateInstance<UseCaseGlobalInstaller>();

            installer.m_Game = game;

            return installer;
        }

        /// <summary>
        /// The follower driver the field module is given from the next field on, as a game binding its own globally gives
        /// it; null for the field module's own.
        /// </summary>
        internal void UseFollowers(IFollowerDriver followers)
        {
            m_Container.Unbind<IFollowerDriver>();

            if (followers != null)
            {
                m_Container.BindSingletonFromInstance(followers);
            }
        }

        public override void InstallBindings(IDIContainer container)
        {
            m_Container = container;

            m_Game.InstallBindings(container);

            container.Unbind<IModuleRouter>();
            container.BindSingleton<IModuleRouter, UseCaseRouter>();
        }

        public override Task Bootstrap(IDIResolver resolver)
        {
            m_Resolver = resolver;

            return m_Game.Bootstrap(resolver);
        }
    }
}
