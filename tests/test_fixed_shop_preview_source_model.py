"""Synthetic parser model, not C# execution or full production compilation."""
import re
import unittest

WHITESPACE=r'[ \t\r\n\f\v]'
PATTERN=(r'\A\s*function\s+main\s*\(\s*\)\s*Sale\s*\(\s*([1-9][0-9]*)\s*\)\s*;?\s*end\s*;?\s*\Z').replace(r'\s',WHITESPACE)

def literal_sale(text):
    kept=[]
    for line in text.replace('\r\n','\n').replace('\r','\n').split('\n'):
        pos=line.find('--')
        if pos>=0 and line[pos+2:].startswith('['):raise ValueError('long_comment')
        kept.append(line if pos<0 else line[:pos])
    match=re.fullmatch(PATTERN,'\n'.join(kept)+'\n')
    if not match or int(match[1])>2147483647:raise ValueError('shape')
    return int(match[1])

class Cases(unittest.TestCase):
    def test_literal(self):
        self.assertEqual(30,literal_sale('-- source\r\nfunction main()\r\n Sale(30);\r\nend;'))
    def test_reject_extra_operations(self):
        for text in ['function main() Sale(30); AddItem(1); end', 'Sale(30)', 'function main() if x then Sale(30) end end', 'function main() Sale(15+15) end', 'function main() Sale(30,100) end']:
            with self.assertRaises(ValueError):literal_sale(text)
    def test_reject_hidden_and_non_ascii_syntax(self):
        for text in ['--[[\nfunction main() Sale(30) end\n]]', 'function\u3000main() Sale(30) end', 'function main() Sale(30) end\x00', 'function main() Sale(2147483648) end']:
            with self.assertRaises(ValueError):literal_sale(text)
    def test_bare_cr_cannot_hide_side_effect(self):
        with self.assertRaises(ValueError):
            literal_sale('-- comment\rAddItem(1);\nfunction main() Sale(30) end')
        self.assertEqual(30,literal_sale('-- comment\rfunction main()\r Sale(30);\rend;'))
    def test_native_index_chain(self):
        self.assertEqual(31,(30-1)+2)
        self.assertEqual(127,(126-1)+2)
        self.assertEqual(1,1 if ''=='' else 0)
        self.assertEqual(99,int('99'))

if __name__=='__main__':unittest.main()
