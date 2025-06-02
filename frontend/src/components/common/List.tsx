import React from 'react'

interface ListProps {
    listName: string;
    adminButtons?: [boolean, boolean] | boolean | null;
    userButtons?: boolean;
    columnNames: string[];
    data: Record<string, any>[];
    error?: string | null;
    handleDelete?: (e: React.MouseEvent<HTMLButtonElement>) => void;
    handleEdit?: (e: React.MouseEvent<HTMLButtonElement>) => void;
    handleView?: (e: React.MouseEvent<HTMLButtonElement>) => void;
    id: string;
}

const List: React.FC<ListProps> = ({ listName, adminButtons = null, userButtons = false, columnNames, data, error, handleDelete, handleEdit, handleView, id }) => {
    if (adminButtons === true) adminButtons = [true, true]
    //console.log(adminButtons)
    return (
        <div>
            <h1>{listName}</h1>

            {error && <p>{error}</p>}

            <table className='table table-striped'>
                <thead>
                    <tr>
                        {columnNames.map((columnName) => (
                            <th key={columnName}>{columnName}</th>
                        ))}
                        {adminButtons && <th>Actions</th>}
                        {userButtons && <th></th>}
                    </tr>
                </thead>
                <tbody>
                    {data.map((item) => (
                        <tr key={item[id]}>
                            {
                                Object.keys(item).map((key) => (
                                    <td key={key}>{item[key]}</td>
                                ))
                            }
                            {adminButtons && <td>
                                {adminButtons[0] && <><button className='btn btn-sm btn-danger' value={item[id]} onClick={handleDelete}>Delete</button>{' '}</>}
                                {adminButtons[1] && <button className='btn btn-sm btn-warning' value={item[id]} onClick={handleEdit}>Edit</button>}
                            </td>}
                            {userButtons && <td>
                                <button className='btn btn-sm btn-primary' value={item[id]} onClick={handleView}>Show</button>
                            </td>}
                        </tr>
                    ))}
                </tbody>
            </table>
        </div >
    );
}

export default List