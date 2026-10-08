
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000006a7533 <_ZN10KMissleSetD1Ev@@Base+0x12241>:
  6a7533:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  6a753a:	eb 3d                	jmp    6a7579 <_ZN10KMissleSetD1Ev@@Base+0x12287>
  6a753c:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6a753f:	48 98                	cdqe
  6a7541:	48 89 c2             	mov    rdx,rax
  6a7544:	48 c1 e2 06          	shl    rdx,0x6
  6a7548:	48 8d 05 d1 eb d0 00 	lea    rax,[rip+0xd0ebd1]        # 13b6120 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x52c20>
  6a754f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a7553:	48 89 c2             	mov    rdx,rax
  6a7556:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a755a:	48 89 d6             	mov    rsi,rdx
  6a755d:	48 89 c7             	mov    rdi,rax
  6a7560:	e8 b3 46 da ff       	call   44bc18 <strcmp@plt>
  6a7565:	85 c0                	test   eax,eax
  6a7567:	75 0c                	jne    6a7575 <_ZN10KMissleSetD1Ev@@Base+0x12283>
  6a7569:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a756d:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  6a7570:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a7573:	eb 12                	jmp    6a7587 <_ZN10KMissleSetD1Ev@@Base+0x12295>
  6a7575:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  6a7579:	81 7d f8 41 02 00 00 	cmp    DWORD PTR [rbp-0x8],0x241
  6a7580:	0f 9e c0             	setle  al
  6a7583:	84 c0                	test   al,al
  6a7585:	75 b5                	jne    6a753c <_ZN10KMissleSetD1Ev@@Base+0x1224a>
