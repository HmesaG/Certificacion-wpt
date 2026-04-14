"""
Factory para crear generadores de ECF según el tipo de comprobante
"""

from .ecf_31 import ECF31Generator
from .ecf_32 import ECF32Generator
from .ecf_33 import ECF33Generator
from .ecf_34 import ECF34Generator
from .ecf_41 import ECF41Generator
from .ecf_43 import ECF43Generator
from .ecf_44 import ECF44Generator
from .ecf_45 import ECF45Generator
from .ecf_46 import ECF46Generator
from .ecf_47 import ECF47Generator


class ECFGeneratorFactory:
    """Factory para crear generadores de ECF"""

    GENERATORS = {
        '31': ECF31Generator,
        '32': ECF32Generator,
        '33': ECF33Generator,
        '34': ECF34Generator,
        '41': ECF41Generator,
        '43': ECF43Generator,
        '44': ECF44Generator,
        '45': ECF45Generator,
        '46': ECF46Generator,
        '47': ECF47Generator,
    }

    @classmethod
    def create(cls, tipocf, row):
        """Crea el generador adecuado según el tipo de ECF"""
        generator_class = cls.GENERATORS.get(tipocf)

        if generator_class is None:
            print(f"ERROR: No hay generador para ECF-{tipocf}")
            raise ValueError(f"Tipo de ECF no soportado: {tipocf}")

        return generator_class(row)

    @classmethod
    def get_supported_types(cls):
        """Retorna lista de tipos soportados"""
        return list(cls.GENERATORS.keys())
