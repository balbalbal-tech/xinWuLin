"""Small synthetic ownership model; NOT Host/native/C# execution."""
import unittest

class Menu:
    def __init__(self):
        self.scope=object();self.creation=object();self.token='new';self.sequence=1;self.open=True
    def request(self,scope,creation,token,sequence,distance2,close=False):
        if scope is not self.scope or sequence<=self.sequence:return False
        self.sequence=sequence
        if creation is not self.creation or distance2>4 or token!=self.token:return False
        if close:self.open=False
        return True

class Cases(unittest.TestCase):
    def test_current_owner(self):
        m=Menu();self.assertTrue(m.request(m.scope,m.creation,m.token,2,4))
    def test_old_scope(self):
        m=Menu();self.assertFalse(m.request(object(),m.creation,m.token,2,0,True));self.assertTrue(m.open)
    def test_new_creation(self):
        m=Menu();self.assertFalse(m.request(m.scope,object(),m.token,2,0,True));self.assertTrue(m.open)
    def test_late_close(self):
        m=Menu();self.assertFalse(m.request(m.scope,m.creation,'old',2,0,True));self.assertTrue(m.open)
    def test_replay(self):
        m=Menu();self.assertFalse(m.request(m.scope,m.creation,m.token,1,0));self.assertEqual(m.sequence,1)
    def test_contact_boundary(self):
        m=Menu();self.assertFalse(m.request(m.scope,m.creation,m.token,2,4.0001));self.assertTrue(m.open)
    def test_matching_close(self):
        m=Menu();self.assertTrue(m.request(m.scope,m.creation,m.token,2,0,True));self.assertFalse(m.open)

if __name__=='__main__':unittest.main()
