import SidebarItem from './SidebarItem'

const AdminSidebar = () => {
    const usersItems = [
        { link: 'extras', label: 'Extras Type' },
        { link: 'a', label: 'A' },
        { link: 'b', label: 'B' },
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