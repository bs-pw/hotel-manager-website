import React from 'react'

interface FormInputProps {
    name: string;
    labelName: string;
    type: string;
    defaultValue?: string | number | readonly string[] | undefined;
    required?: boolean;
}

const FormInput: React.FC<FormInputProps> = ({ name, labelName, type, defaultValue, required = true }) => {
    return (
        <div className="mb-3">
            <label htmlFor={name} className="form-label">{labelName}</label>
            <input
                type={type}
                className="form-control"
                id={name}
                name={name}
                defaultValue={defaultValue}
                required={required}
            />
        </div>
    )
}

export default FormInput