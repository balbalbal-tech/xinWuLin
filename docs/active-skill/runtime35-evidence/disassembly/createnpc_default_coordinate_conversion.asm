
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e39513 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2dc8f>:
  e39513:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  e39516:	83 f8 01             	cmp    eax,0x1
  e39519:	74 28                	je     e39543 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2dcbf>
  e3951b:	83 f8 02             	cmp    eax,0x2
  e3951e:	0f 84 04 02 00 00    	je     e39728 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2dea4>
  e39524:	85 c0                	test   eax,eax
  e39526:	0f 85 db 03 00 00    	jne    e39907 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2e083>
  e3952c:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  e3952f:	c1 e0 05             	shl    eax,0x5
  e39532:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  e39535:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  e39538:	c1 e0 05             	shl    eax,0x5
  e3953b:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  e3953e:	e9 d6 03 00 00       	jmp    e39919 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2e095>
