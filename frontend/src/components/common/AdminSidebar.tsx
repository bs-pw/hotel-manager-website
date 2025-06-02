import SidebarItem from './SidebarItem'

const AdminSidebar = () => {
    const usersItems = [
        { link: 'dashboard', label: '<i class="bi bi-speedometer2"></i> Dashboard' },
        { link: 'amenity', label: '<i class="bi bi-wifi"></i> Amenity Type' },
        { link: 'extras', label: '<i class="bi bi-plugin"></i> Extras Type' },
        { link: 'facility', label: '<i class="bi bi-rocket"></i> Facilities Type' },
        { link: 'employee', label: '<i class="bi bi-suitcase-lg"></i> Employees' },
        { link: 'hotel', label: '<i class="bi bi-building"></i> Hotels' },
    ];


    return (
        <div className="bg-dark text-white p-3" style={{
            width: 250,
            borderTopLeftRadius: "0.5rem",
            borderBottomLeftRadius: "0.5rem",
        }}>
            <h2 className="mb-4">Menu</h2>
            <ul className="nav flex-column">
                {
                    usersItems.map((item, index) => (
                        <SidebarItem key={index} link={item.link} label={item.label} />
                    ))
                }
            </ul>
        </div>
    )
}

export default AdminSidebar;