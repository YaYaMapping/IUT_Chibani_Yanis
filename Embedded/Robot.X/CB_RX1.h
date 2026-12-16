/* 
 * File:   CB_RX1.h
 * Author: E306-PC5
 *
 * Created on 16 décembre 2026, 14:12
 */

#ifndef CB_RX1_H
#define	CB_RX1_H

#ifdef	__cplusplus
extern "C" {
#endif

void CB_RX1_Add(unsigned char value);
int CB_RX1_GetDataSize(void);
int CB_RX1_GetRemainingSize(void);


#ifdef	__cplusplus
}
#endif

#endif	/* CB_RX1_H */

