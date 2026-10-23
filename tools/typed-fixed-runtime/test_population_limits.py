"""Synthetic boundary model only, not execution of the C# production parser/pool."""
import hashlib,struct,unittest
M=1024*1024
DEFAULT=(400,20,200,512*M)
def resolve(values):
    if values is None: values=DEFAULT
    if len(values)!=4 or any(v is None or type(v) is not int for v in values): raise ValueError('required_integer')
    dynamic,fixed,anchors,memory=values
    if not (0<=dynamic<=10000 and 0<=fixed<=10000 and 0<=anchors<=100000 and 1<=memory<=512*M):raise ValueError('range')
    ordinary=dynamic+fixed+4;avatar=ordinary+2;npcslots=avatar+1;playerslots=3
    required=avatar*M+2*2*M+(npcslots+3*playerslots)*8+4096
    if required>memory:raise ValueError('pool')
    digest=None if values==DEFAULT else hashlib.sha256(struct.pack('<iiiq',*values)).hexdigest()
    return values,required,digest
class Limits(unittest.TestCase):
    def test_defaults(self):
        self.assertEqual(resolve(None),resolve(DEFAULT));self.assertIsNone(resolve(DEFAULT)[2])
    def test_fixed38(self):
        self.assertIsNotNone(resolve((400,38,200,512*M))[2])
    def test_every_nondefault_bound_changes_identity(self):
        outputs=[resolve(v)[2] for v in [(399,20,200,512*M),(400,19,200,512*M),(400,20,201,512*M),(400,20,200,511*M)]]
        self.assertEqual(len(set(outputs)),4);self.assertNotIn(None,outputs)
    def test_invalid(self):
        for values in [(None,20,200,512*M),(-1,20,200,512*M),(400,-1,200,512*M),(400,20,-1,512*M),(10001,20,200,512*M),(400,10001,200,512*M),(400,20,100001,512*M),(400,20,200,0),(400,20,200,512*M+1),(2147483647,20,200,512*M),(400,2147483647,200,512*M),(400,20,200,9223372036854775807),(10000,0,200,512*M),(400,10000,200,512*M),(400,20,200,64*M),(400.0,20,200,512*M)]:
            with self.subTest(values=values),self.assertRaises(ValueError):resolve(values)
if __name__=='__main__':unittest.main()
