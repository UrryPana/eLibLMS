// Responsive Sidepanel: mobile drawer, desktop/tablet collapse, and bottom user menu
(function () {
    const COLLAPSE_KEY = 'sidebarCollapsed';

    document.addEventListener('DOMContentLoaded', () => {
        const sidebar = document.getElementById('sidebar');
        const overlay = document.getElementById('sidebarOverlay');
        const openBtn = document.getElementById('openSidebar');
        const closeBtn = document.getElementById('closeSidebar');
        const collapseBtn = document.getElementById('collapseSidebarBtn');
        const userMenuBtn = document.getElementById('userMenuBtn');
        const userMenu = document.getElementById('userMenu');

        if (!sidebar) return;

        // Mobile drawer
        function openMobileSidebar() {
            sidebar.classList.remove('-translate-x-full');
            overlay?.classList.remove('hidden');
            document.body.classList.add('overflow-hidden');
            openBtn?.setAttribute('aria-expanded', 'true');
            overlay?.setAttribute('aria-hidden', 'false');
        }

        function closeMobileSidebar() {
            sidebar.classList.add('-translate-x-full');
            overlay?.classList.add('hidden');
            document.body.classList.remove('overflow-hidden');
            openBtn?.setAttribute('aria-expanded', 'false');
            overlay?.setAttribute('aria-hidden', 'true');
        }

        openBtn?.addEventListener('click', openMobileSidebar);
        closeBtn?.addEventListener('click', closeMobileSidebar);
        overlay?.addEventListener('click', closeMobileSidebar);

        sidebar.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', () => {
                if (window.innerWidth < 768) {
                    closeMobileSidebar();
                }
            });
        });

        // Desktop & Tablet collapsible state
        function setCollapsed(collapsed) {
            sidebar.classList.toggle('md:w-20', collapsed);
            sidebar.classList.toggle('md:w-64', !collapsed);
            sidebar.dataset.collapsed = collapsed ? 'true' : 'false';

            sidebar.querySelectorAll('[data-sidebar-text]').forEach(el => {
                el.classList.toggle('md:hidden', collapsed);
            });
            sidebar.querySelectorAll('[data-sidebar-section-title]').forEach(el => {
                el.classList.toggle('md:hidden', collapsed);
            });
            sidebar.querySelectorAll('[data-sidebar-nav-item]').forEach(el => {
                el.classList.toggle('md:justify-center', collapsed);
            });

            const collapseIcon = collapseBtn?.querySelector('svg');
            if (collapseIcon) {
                collapseIcon.classList.toggle('rotate-180', collapsed);
            }
            collapseBtn?.setAttribute('aria-expanded', (!collapsed).toString());
            localStorage.setItem(COLLAPSE_KEY, collapsed ? 'true' : 'false');
        }

        const savedCollapsed = localStorage.getItem(COLLAPSE_KEY) === 'true';
        if (savedCollapsed) {
            setCollapsed(true);
        }

        collapseBtn?.addEventListener('click', () => {
            const currentlyCollapsed = sidebar.dataset.collapsed === 'true';
            setCollapsed(!currentlyCollapsed);
        });

        // Bottom user profile menu
        function closeUserMenu() {
            userMenu?.classList.add('hidden');
            userMenuBtn?.setAttribute('aria-expanded', 'false');
        }

        userMenuBtn?.addEventListener('click', (e) => {
            e.stopPropagation();
            const isHidden = userMenu?.classList.contains('hidden');
            userMenu?.classList.toggle('hidden', !isHidden);
            userMenuBtn.setAttribute('aria-expanded', isHidden ? 'true' : 'false');
        });

        document.addEventListener('click', (e) => {
            if (userMenu && !userMenu.classList.contains('hidden')) {
                if (!userMenu.contains(e.target) && !userMenuBtn?.contains(e.target)) {
                    closeUserMenu();
                }
            }
        });

        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                if (!sidebar.classList.contains('-translate-x-full') && window.innerWidth < 768) {
                    closeMobileSidebar();
                }
                closeUserMenu();
            }
        });
    });
})();
