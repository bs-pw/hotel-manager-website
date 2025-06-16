import React from 'react'

type FormTextareaProps = {
    name: string;
    labelName: string;
    defaultValue?: string;
    required?: boolean;
};

const FormTextarea: React.FC<FormTextareaProps> = ({
    name,
    labelName,
    defaultValue = "",
    required = true
}) => {
    return (
        <div className="mb-3">
            <label htmlFor={name} className="form-label">{labelName}</label>
            <textarea
                className="form-control"
                id={name}
                name={name}
                defaultValue={defaultValue}
                required={required}
            ></textarea>
        </div>
    );
};

export default FormTextarea