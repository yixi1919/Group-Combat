"""Canonical XLSX -> current decoder format. No legacy balance multipliers are reapplied."""
import sys
from import_balance_workbook import main
if __name__=="__main__":
    sys.exit(main(sys.argv[1:]+(["--export"] if "--export" not in sys.argv[1:] else [])))
