import React from 'react'

interface FormInputProps {
    name: string;
    labelName: string;
    type: string;
    defaultValue?: string | number | readonly string[] | undefined;
    required?: boolean;
    placeholder?: string;
    autoComplete?: "on" | "off";
}

const FormInput: React.FC<FormInputProps> = ({ name, labelName, type, defaultValue, required = true, placeholder, autoComplete = 'on' }) => {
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
                placeholder={placeholder}
                autoComplete={autoComplete}
            />
        </div>
    )
}

export default FormInput