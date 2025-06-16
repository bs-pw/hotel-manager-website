import SidebarItem from './SidebarItem'

const AdminSidebar = () => {
    const advancedItems = [
        { link: 'dashboard', label: '<i class="bi bi-speedometer2"></i> Dashboard' },
        { link: 'employee', label: '<i class="bi bi-suitcase-lg"></i> Employees' },
        { link: 'hotel', label: '<i class="bi bi-building"></i> Hotels' },
    ];

    const clientItems = [
        { link: 'client/company', label: '<i class="bi bi-building"></i></i> Company Client' },
        { link: 'client/private', label: '<i class="bi bi-person"></i> Private Client' },
    ]
    const dictionaryItems = [
        { link: 'amenity', label: '<i class="bi bi-wifi"></i> Amenity Type' },
        { link: 'contact_information_type', label: '<i class="bi bi-person-lines-fill"></i> Contact Information Type' },
        { link: 'extras', label: '<i class="bi bi-plugin"></i> Extras Type' },
        { link: 'facility', label: '<i class="bi bi-rocket"></i> Facilities Type' },
        { link: 'payment_method', label: '<i class="bi bi-wallet"></i> Payment Method' },
        { link: 'room_standard', label: '<i class="bi bi-door-closed"></i> Room Standard' },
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
                    advancedItems.map((item, index) => (
                        <SidebarItem key={index} link={item.link} label={item.label} />
                    ))
                }
            </ul>

            <hr />

            <ul className="nav flex-column">
                {
                    clientItems.map((item, index) => (
                        <SidebarItem key={index} link={item.link} label={item.label} />
                    ))
                }
            </ul>

            <hr />

            <ul className="nav flex-column">
                {
                    dictionaryItems.map((item, index) => (
                        <SidebarItem key={index} link={item.link} label={item.label} />
                    ))
                }
            </ul>
        </div>
    )
}

export default AdminSidebar;