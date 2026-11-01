import { FormGroup, FormControlLabel, Checkbox } from "@mui/material";
import { useEffect, useState } from "react";

type Props = {
  items: string[];
  checked: string[];
  onChange: (items: string[]) => void;
};
export const CheckboxButtons = ({ items, checked, onChange }: Props) => {
  const [checkedItems, setCheckedItems] = useState(checked);

  useEffect(() => {
    setCheckedItems(checked);
  }, [checked]);

  const handleToggle = (value: string) => {
    const updateChecked = checkedItems?.includes(value)
      ? checkedItems.filter((item) => item !== value)
      : [...checkedItems, value];

    setCheckedItems(updateChecked);
    onChange(updateChecked);
  };
  return (
    <FormGroup>
      {items.map((item) => (
        <FormControlLabel
          checked={checkedItems.includes(item)}
          onClick={() => handleToggle(item)}
          control={
            <Checkbox color="secondary" sx={{ py: 0.7, fontSize: 40 }} />
          }
          label={item}
          key={item}
        />
      ))}
    </FormGroup>
  );
};
