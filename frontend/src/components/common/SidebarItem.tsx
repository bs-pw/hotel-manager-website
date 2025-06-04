import React from 'react'
import { Link } from 'react-router-dom'

type SidebarItemProps = {
    link: string;
    label: string;
    onClick?: React.MouseEventHandler<HTMLAnchorElement>;
};

const SidebarItem: React.FC<SidebarItemProps> = ({ link, label, onClick }) => {
    return (
        <li className="nav-item">
            <Link to={link} className="nav-link text-white" onClick={onClick} dangerouslySetInnerHTML={{ __html: label }}></Link>
        </li>
    )
}

export default SidebarItem