import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export class AustralianFinancialValidators {
    /**
     * Validates an Australian Business Number (ABN).
     * Algorithm: Weighted Modulo 89
     */
    static abn(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            const value = control.value;
            if (!value) return null;

            const abn = value.toString().replace(/\D/g, '');
            if (abn.length !== 11) return { abnInvalidLength: true };

            const weights = [10, 1, 3, 5, 7, 9, 11, 13, 15, 17, 19];
            let sum = 0;

            for (let i = 0; i < 11; i++) {
                let digit = parseInt(abn[i], 10);
                if (i === 0) digit -= 1;
                sum += digit * weights[i];
            }

            return sum % 89 === 0 ? null : { abnInvalidChecksum: true };
        };
    }

    /**
     * Validates an Australian Tax File Number (TFN).
     * Algorithm: Modulo 11
     */
    static tfn(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            const value = control.value;
            if (!value) return null;

            const tfn = value.toString().replace(/\D/g, '');
            
            if (tfn.length === 8) {
                const weights = [10, 7, 8, 4, 6, 3, 5, 1];
                let sum = 0;
                for (let i = 0; i < 8; i++) {
                    sum += parseInt(tfn[i], 10) * weights[i];
                }
                return sum % 11 === 0 ? null : { tfnInvalidChecksum: true };
            } else if (tfn.length === 9) {
                const weights = [1, 4, 3, 7, 5, 8, 6, 9, 10];
                let sum = 0;
                for (let i = 0; i < 9; i++) {
                    sum += parseInt(tfn[i], 10) * weights[i];
                }
                return sum % 11 === 0 ? null : { tfnInvalidChecksum: true };
            }

            return { tfnInvalidLength: true };
        };
    }

    /**
     * Validates an Australian Company Number (ACN).
     * Algorithm: Weighted Modulo 10
     */
    static acn(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            const value = control.value;
            if (!value) return null;

            const acn = value.toString().replace(/\D/g, '');
            if (acn.length !== 9) return { acnInvalidLength: true };

            const weights = [8, 7, 6, 5, 4, 3, 2, 1];
            let sum = 0;

            for (let i = 0; i < 8; i++) {
                sum += parseInt(acn[i], 10) * weights[i];
            }

            const remainder = sum % 10;
            const complement = (10 - remainder) % 10;
            const checkDigit = parseInt(acn[8], 10);

            return checkDigit === complement ? null : { acnInvalidChecksum: true };
        };
    }
}
