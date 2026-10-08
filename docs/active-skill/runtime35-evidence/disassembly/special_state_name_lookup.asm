
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

000000000070f2fe <_ZN8KBuySellD1Ev@@Base+0x12fb4>:
  70f2fe:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  70f305:	eb 36                	jmp    70f33d <_ZN8KBuySellD1Ev@@Base+0x12ff3>
  70f307:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  70f30a:	48 98                	cdqe
  70f30c:	48 89 c2             	mov    rdx,rax
  70f30f:	48 c1 e2 06          	shl    rdx,0x6
  70f313:	48 8d 05 e6 bd cc 00 	lea    rax,[rip+0xccbde6]        # 13db100 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x194a0>
  70f31a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  70f31e:	48 89 c2             	mov    rdx,rax
  70f321:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f325:	48 89 d6             	mov    rsi,rdx
  70f328:	48 89 c7             	mov    rdi,rax
  70f32b:	e8 e8 c8 d3 ff       	call   44bc18 <strcmp@plt>
  70f330:	85 c0                	test   eax,eax
  70f332:	75 05                	jne    70f339 <_ZN8KBuySellD1Ev@@Base+0x12fef>
  70f334:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  70f337:	eb 69                	jmp    70f3a2 <_ZN8KBuySellD1Ev@@Base+0x13058>
  70f339:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  70f33d:	81 7d f8 41 02 00 00 	cmp    DWORD PTR [rbp-0x8],0x241
  70f344:	0f 9e c0             	setle  al
  70f347:	84 c0                	test   al,al
  70f349:	75 bc                	jne    70f307 <_ZN8KBuySellD1Ev@@Base+0x12fbd>
