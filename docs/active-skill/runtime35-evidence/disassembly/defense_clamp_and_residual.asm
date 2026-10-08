
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005c9b26 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98258>:
  5c9b26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b33:	83 f8 05             	cmp    eax,0x5
  5c9b36:	75 7b                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b38:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9b3f:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b45:	83 f8 05             	cmp    eax,0x5
  5c9b48:	75 69                	jne    5c9bb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982e5>
  5c9b4a:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b50:	6b c8 55             	imul   ecx,eax,0x55
  5c9b53:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b58:	89 c8                	mov    eax,ecx
  5c9b5a:	f7 ea                	imul   edx
  5c9b5c:	c1 fa 05             	sar    edx,0x5
  5c9b5f:	89 c8                	mov    eax,ecx
  5c9b61:	c1 f8 1f             	sar    eax,0x1f
  5c9b64:	89 d1                	mov    ecx,edx
  5c9b66:	29 c1                	sub    ecx,eax
  5c9b68:	89 c8                	mov    eax,ecx
  5c9b6a:	3b 85 f4 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x20c]
  5c9b70:	7d 26                	jge    5c9b98 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x982ca>
  5c9b72:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b78:	6b c8 55             	imul   ecx,eax,0x55
  5c9b7b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b80:	89 c8                	mov    eax,ecx
  5c9b82:	f7 ea                	imul   edx
  5c9b84:	c1 fa 05             	sar    edx,0x5
  5c9b87:	89 c8                	mov    eax,ecx
  5c9b89:	c1 f8 1f             	sar    eax,0x1f
  5c9b8c:	89 d1                	mov    ecx,edx
  5c9b8e:	29 c1                	sub    ecx,eax
  5c9b90:	89 c8                	mov    eax,ecx
  5c9b92:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9b98:	b8 00 00 00 00       	mov    eax,0x0
  5c9b9d:	83 bd f4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9ba4:	0f 49 85 f4 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bab:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bb1:	eb 3b                	jmp    5c9bee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98320>
  5c9bb3:	b8 00 00 00 00       	mov    eax,0x0
  5c9bb8:	83 bd f4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9bbf:	0f 49 85 f4 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bc6:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bcc:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bd2:	3b 85 8c fd ff ff    	cmp    eax,DWORD PTR [rbp-0x274]
  5c9bd8:	7d 08                	jge    5c9be2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98314>
  5c9bda:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9be0:	eb 06                	jmp    5c9be8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9831a>
  5c9be2:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9be8:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bee:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bf4:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c9bfa:	89 d3                	mov    ebx,edx
  5c9bfc:	29 c3                	sub    ebx,eax
  5c9bfe:	89 d8                	mov    eax,ebx
  5c9c00:	48 98                	cdqe
  5c9c02:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
